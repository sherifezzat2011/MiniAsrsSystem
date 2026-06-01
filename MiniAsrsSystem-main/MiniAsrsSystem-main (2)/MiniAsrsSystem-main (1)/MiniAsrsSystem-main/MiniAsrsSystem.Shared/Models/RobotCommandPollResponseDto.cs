namespace MiniAsrsSystem.Shared.Models;

public sealed class RobotCommandPollResponseDto : ApiResponseDto
{
    public RobotCommandDto? Command { get; set; }
}
