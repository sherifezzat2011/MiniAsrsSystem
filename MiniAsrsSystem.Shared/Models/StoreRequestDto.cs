namespace MiniAsrsSystem.Shared.Models;

public sealed class StoreRequestDto
{
    public string ProductQrCode { get; set; } = string.Empty;
    public string? ProductName { get; set; }
}
