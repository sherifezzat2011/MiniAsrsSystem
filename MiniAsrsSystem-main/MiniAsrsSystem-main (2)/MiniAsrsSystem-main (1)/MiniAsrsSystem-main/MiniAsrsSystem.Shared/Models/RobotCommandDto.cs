using MiniAsrsSystem.Shared.Enums;

namespace MiniAsrsSystem.Shared.Models;

public sealed class RobotCommandDto
{
    public Guid Id { get; set; }
    public string DeviceId { get; set; } = string.Empty;
    public RobotOperationType OperationType { get; set; }
    public RobotCommandStatus Status { get; set; }
    public int SlotNumber { get; set; }
    public string ProductQrCode { get; set; } = string.Empty;
    public string? ProductName { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public string Message { get; set; } = string.Empty;
}
