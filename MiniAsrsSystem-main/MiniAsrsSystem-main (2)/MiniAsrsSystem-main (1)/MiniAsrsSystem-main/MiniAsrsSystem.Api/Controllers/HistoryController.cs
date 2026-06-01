using Microsoft.AspNetCore.Mvc;
using MiniAsrsSystem.Api.Services;
using MiniAsrsSystem.Shared.Models;

namespace MiniAsrsSystem.Api.Controllers;

[ApiController]
[Route("api/history")]
public sealed class HistoryController(IStorageService storageService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OperationHistoryDto>>> GetHistory(CancellationToken cancellationToken)
        => Ok(await storageService.GetHistoryAsync(cancellationToken));
}
