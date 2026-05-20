namespace MiniAsrsSystem.Shared.Models;

public sealed class ConfirmStoreRequestDto
{
    public string ProductQrCode { get; set; } = string.Empty;
    public int SlotNumber { get; set; }
}
