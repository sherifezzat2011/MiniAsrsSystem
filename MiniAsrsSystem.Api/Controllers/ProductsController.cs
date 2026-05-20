using Microsoft.AspNetCore.Mvc;
using MiniAsrsSystem.Api.Services;
using MiniAsrsSystem.Shared.Models;

namespace MiniAsrsSystem.Api.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(IStorageService storageService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetProducts(CancellationToken cancellationToken)
        => Ok(await storageService.GetStoredProductsAsync(cancellationToken));
}
