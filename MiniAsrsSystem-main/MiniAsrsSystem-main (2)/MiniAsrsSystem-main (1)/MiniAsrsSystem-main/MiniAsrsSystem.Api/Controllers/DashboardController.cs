using Microsoft.AspNetCore.Mvc;
using MiniAsrsSystem.Api.Services;
using MiniAsrsSystem.Shared.Models;

namespace MiniAsrsSystem.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
public sealed class DashboardController(IStorageService storageService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<DashboardDto>> GetDashboard(CancellationToken cancellationToken)
        => Ok(await storageService.GetDashboardAsync(cancellationToken));
}
