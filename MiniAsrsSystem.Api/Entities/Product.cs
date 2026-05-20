namespace MiniAsrsSystem.Api.Entities;

public sealed class Product
{
    public int Id { get; set; }
    public string QrCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}
