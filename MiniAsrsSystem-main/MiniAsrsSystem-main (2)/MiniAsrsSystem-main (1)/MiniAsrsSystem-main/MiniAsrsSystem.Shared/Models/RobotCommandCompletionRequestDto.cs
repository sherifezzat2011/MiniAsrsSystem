namespace MiniAsrsSystem.Shared.Models;

public sealed class RobotCommandCompletionRequestDto
{
    public Guid CommandId { get; set; }
    public string DeviceId { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string? FailureMessage { get; set; }
}
