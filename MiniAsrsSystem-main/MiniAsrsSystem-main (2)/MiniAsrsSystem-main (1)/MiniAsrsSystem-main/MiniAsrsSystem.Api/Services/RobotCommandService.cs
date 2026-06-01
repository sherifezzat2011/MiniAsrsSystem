using MiniAsrsSystem.Shared.Enums;
using MiniAsrsSystem.Shared.Models;

namespace MiniAsrsSystem.Api.Services;

public sealed class RobotCommandService(IServiceScopeFactory scopeFactory) : IRobotCommandService
{
    private const string DefaultDeviceId = "esp32-1";
    private static readonly Lock SyncRoot = new();
    private static readonly List<RobotCommandState> Commands = [];

    public Task EnqueueStoreCommandAsync(string productQrCode, string? productName, int slotNumber, CancellationToken cancellationToken = default)
        => EnqueueCommandAsync(RobotOperationType.Store, productQrCode, productName, slotNumber, cancellationToken);

    public Task EnqueueRetrieveCommandAsync(string productQrCode, string? productName, int slotNumber, CancellationToken cancellationToken = default)
        => EnqueueCommandAsync(RobotOperationType.Retrieve, productQrCode, productName, slotNumber, cancellationToken);

    public Task<RobotCommandPollResponseDto> GetNextCommandAsync(string? deviceId, CancellationToken cancellationToken = default)
    {
        var resolvedDeviceId = string.IsNullOrWhiteSpace(deviceId) ? DefaultDeviceId : deviceId.Trim();

        lock (SyncRoot)
        {
            var command = Commands
                .Where(item => item.Status is RobotCommandStatus.Pending or RobotCommandStatus.InProgress)
                .OrderBy(item => item.CreatedAtUtc)
                .FirstOrDefault(item =>
                    item.Status == RobotCommandStatus.Pending ||
                    string.Equals(item.DeviceId, resolvedDeviceId, StringComparison.OrdinalIgnoreCase));

            if (command is null)
            {
                return Task.FromResult(new RobotCommandPollResponseDto
                {
                    Success = false,
                    Message = "No pending robot commands."
                });
            }

            command.DeviceId = resolvedDeviceId;
            command.Status = RobotCommandStatus.InProgress;
            command.UpdatedAtUtc = DateTime.UtcNow;

            return Task.FromResult(new RobotCommandPollResponseDto
            {
                Success = true,
                Message = "Robot command ready.",
                Command = command.ToDto()
            });
        }
    }

    public async Task<ApiResponseDto> CompleteCommandAsync(RobotCommandCompletionRequestDto request, CancellationToken cancellationToken = default)
    {
        RobotCommandState? command;

        lock (SyncRoot)
        {
            command = Commands.FirstOrDefault(item => item.Id == request.CommandId);
            if (command is null)
            {
                return new ApiResponseDto
                {
                    Success = false,
                    Message = "Robot command not found."
                };
            }

            if (command.Status is RobotCommandStatus.Completed or RobotCommandStatus.Failed)
            {
                return new ApiResponseDto
                {
                    Success = false,
                    Message = "Robot command is already closed."
                };
            }

            if (!string.IsNullOrWhiteSpace(request.DeviceId))
            {
                command.DeviceId = request.DeviceId.Trim();
            }

            command.UpdatedAtUtc = DateTime.UtcNow;
        }

        if (!request.Success)
        {
            lock (SyncRoot)
            {
                command.Status = RobotCommandStatus.Failed;
                command.Message = string.IsNullOrWhiteSpace(request.FailureMessage)
                    ? "Robot reported a movement failure."
                    : request.FailureMessage.Trim();
            }

            return new ApiResponseDto
            {
                Success = false,
                Message = command.Message
            };
        }

        using var scope = scopeFactory.CreateScope();
        var storageService = scope.ServiceProvider.GetRequiredService<IStorageService>();

        ApiResponseDto storageResult = command.OperationType switch
        {
            RobotOperationType.Store => await storageService.ConfirmStoreAsync(new ConfirmStoreRequestDto
            {
                ProductQrCode = command.ProductQrCode,
                SlotNumber = command.SlotNumber
            }, cancellationToken),
            RobotOperationType.Retrieve => await storageService.ConfirmRetrieveAsync(new ConfirmRetrieveRequestDto
            {
                ProductQrCode = command.ProductQrCode,
                SlotNumber = command.SlotNumber
            }, cancellationToken),
            _ => new ApiResponseDto
            {
                Success = false,
                Message = "Unsupported robot operation."
            }
        };

        lock (SyncRoot)
        {
            command.Status = storageResult.Success
                ? RobotCommandStatus.Completed
                : RobotCommandStatus.Failed;
            command.Message = storageResult.Message;
            command.UpdatedAtUtc = DateTime.UtcNow;
        }

        return storageResult;
    }

    private Task EnqueueCommandAsync(
        RobotOperationType operationType,
        string productQrCode,
        string? productName,
        int slotNumber,
        CancellationToken cancellationToken)
    {
        lock (SyncRoot)
        {
            var existingCommand = Commands.FirstOrDefault(item =>
                item.Status is RobotCommandStatus.Pending or RobotCommandStatus.InProgress &&
                item.OperationType == operationType &&
                item.SlotNumber == slotNumber &&
                string.Equals(item.ProductQrCode, productQrCode, StringComparison.OrdinalIgnoreCase));

            if (existingCommand is not null)
            {
                return Task.CompletedTask;
            }

            Commands.Add(new RobotCommandState
            {
                Id = Guid.NewGuid(),
                DeviceId = DefaultDeviceId,
                OperationType = operationType,
                Status = RobotCommandStatus.Pending,
                SlotNumber = slotNumber,
                ProductQrCode = productQrCode,
                ProductName = productName,
                CreatedAtUtc = DateTime.UtcNow,
                Message = BuildMessage(operationType, slotNumber)
            });
        }

        return Task.CompletedTask;
    }

    private static string BuildMessage(RobotOperationType operationType, int slotNumber)
        => operationType switch
        {
            RobotOperationType.Store => $"Move product to slot {slotNumber} and confirm storage.",
            RobotOperationType.Retrieve => $"Move to slot {slotNumber}, collect the product, and confirm retrieval.",
            _ => $"Execute robot command for slot {slotNumber}."
        };

    private sealed class RobotCommandState
    {
        public Guid Id { get; set; }
        public string DeviceId { get; set; } = DefaultDeviceId;
        public RobotOperationType OperationType { get; set; }
        public RobotCommandStatus Status { get; set; }
        public int SlotNumber { get; set; }
        public string ProductQrCode { get; set; } = string.Empty;
        public string? ProductName { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public DateTime? UpdatedAtUtc { get; set; }
        public string Message { get; set; } = string.Empty;

        public RobotCommandDto ToDto() => new()
        {
            Id = Id,
            DeviceId = DeviceId,
            OperationType = OperationType,
            Status = Status,
            SlotNumber = SlotNumber,
            ProductQrCode = ProductQrCode,
            ProductName = ProductName,
            CreatedAtUtc = CreatedAtUtc,
            UpdatedAtUtc = UpdatedAtUtc,
            Message = Message
        };
    }
}
