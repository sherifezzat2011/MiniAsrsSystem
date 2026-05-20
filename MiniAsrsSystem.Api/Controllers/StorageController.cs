using Microsoft.AspNetCore.Mvc;
using MiniAsrsSystem.Api.Services;
using MiniAsrsSystem.Shared.Models;

namespace MiniAsrsSystem.Api.Controllers;

[ApiController]
[Route("api/storage")]
public sealed class StorageController(IStorageService storageService) : ControllerBase
{
    [HttpPost("store-request")]
    public async Task<ActionResult<StoreRequestResponseDto>> StoreRequest(StoreRequestDto request, CancellationToken cancellationToken)
        => Ok(await storageService.RequestStoreAsync(request, cancellationToken));

    [HttpPost("confirm-store")]
    public async Task<ActionResult<ApiResponseDto>> ConfirmStore(ConfirmStoreRequestDto request, CancellationToken cancellationToken)
        => Ok(await storageService.ConfirmStoreAsync(request, cancellationToken));

    [HttpPost("retrieve-request")]
    public async Task<ActionResult<RetrieveRequestResponseDto>> RetrieveRequest(RetrieveRequestDto request, CancellationToken cancellationToken)
        => Ok(await storageService.RequestRetrieveAsync(request, cancellationToken));

    [HttpPost("confirm-retrieve")]
    public async Task<ActionResult<ApiResponseDto>> ConfirmRetrieve(ConfirmRetrieveRequestDto request, CancellationToken cancellationToken)
        => Ok(await storageService.ConfirmRetrieveAsync(request, cancellationToken));

    [HttpGet("slots")]
    public async Task<ActionResult<IReadOnlyList<StorageSlotDto>>> GetSlots(CancellationToken cancellationToken)
        => Ok(await storageService.GetSlotsAsync(cancellationToken));
}
