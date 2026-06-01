using MiniAsrsSystem.Shared.Models;

namespace MiniAsrsSystem.Api.Services;

public interface IRobotCommandService
{
    Task EnqueueStoreCommandAsync(string productQrCode, string? productName, int slotNumber, CancellationToken cancellationToken = default);
    Task EnqueueRetrieveCommandAsync(string productQrCode, string? productName, int slotNumber, CancellationToken cancellationToken = default);
    Task<RobotCommandPollResponseDto> GetNextCommandAsync(string? deviceId, CancellationToken cancellationToken = default);
    Task<ApiResponseDto> CompleteCommandAsync(RobotCommandCompletionRequestDto request, CancellationToken cancellationToken = default);
}
