namespace MiniAsrsSystem.Shared.Models;

public sealed class ConfirmRetrieveRequestDto
{
    public string ProductQrCode { get; set; } = string.Empty;
    public int SlotNumber { get; set; }
}
