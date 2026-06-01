namespace MiniAsrsSystem.Shared.Models;

public sealed class DashboardDto
{
    public int TotalSlots { get; set; }
    public int EmptySlots { get; set; }
    public int OccupiedSlots { get; set; }
    public int ReservedSlots { get; set; }
    public List<StorageSlotDto> CurrentSlots { get; set; } = [];
    public List<ProductDto> StoredProducts { get; set; } = [];
    public List<OperationHistoryDto> LatestHistory { get; set; } = [];
}
