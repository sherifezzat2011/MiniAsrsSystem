namespace MiniAsrsSystem.Shared.Models;

public sealed class ProductDto
{
    public int Id { get; set; }
    public string QrCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int SlotNumber { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
