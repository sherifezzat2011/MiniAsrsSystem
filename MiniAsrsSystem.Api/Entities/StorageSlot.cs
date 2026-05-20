using MiniAsrsSystem.Shared.Enums;

namespace MiniAsrsSystem.Api.Entities;

public sealed class StorageSlot
{
    public int Id { get; set; }
    public int SlotNumber { get; set; }
    public SlotStatus Status { get; set; }
    public string? ProductQrCode { get; set; }
    public string? ProductName { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
