using Microsoft.AspNetCore.Mvc;
using MiniAsrsSystem.Api.Services;
using MiniAsrsSystem.Shared.Models;

namespace MiniAsrsSystem.Api.Controllers;

[ApiController]
[Route("api/robot")]
public sealed class RobotController(IRobotCommandService robotCommandService) : ControllerBase
{
    [HttpGet("next-command")]
    public async Task<ActionResult<RobotCommandPollResponseDto>> GetNextCommand(
        [FromQuery] string? deviceId,
        CancellationToken cancellationToken)
        => Ok(await robotCommandService.GetNextCommandAsync(deviceId, cancellationToken));

    [HttpPost("complete-command")]
    public async Task<ActionResult<ApiResponseDto>> CompleteCommand(
        RobotCommandCompletionRequestDto request,
        CancellationToken cancellationToken)
        => Ok(await robotCommandService.CompleteCommandAsync(request, cancellationToken));
}
