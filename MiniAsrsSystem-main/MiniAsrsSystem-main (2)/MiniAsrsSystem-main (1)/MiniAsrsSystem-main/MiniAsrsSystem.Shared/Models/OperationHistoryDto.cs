namespace MiniAsrsSystem.Shared.Models;

public sealed class OperationHistoryDto
{
    public int Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public string ProductQrCode { get; set; } = string.Empty;
    public string? ProductName { get; set; }
    public int? SlotNumber { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}
