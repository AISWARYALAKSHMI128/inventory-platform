using Inventory.Application.Common;
using Inventory.Application.Stock;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class StockController : ControllerBase
{
    private readonly StockService _stock;

    public StockController(StockService stock)
    {
        _stock = stock;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<StockLevelDto>>> GetLevels(
        [FromQuery] int? locationId,
        [FromQuery] int? productId,
        [FromQuery] string? search,
        [FromQuery] bool lowStockOnly = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _stock.GetLevelsAsync(locationId, productId, search, lowStockOnly, page, pageSize, ct);
        return Ok(result);
    }

    [HttpGet("{productId:int}/movements")]
    public async Task<ActionResult<PagedResult<StockMovementDto>>> GetMovements(
        int productId,
        [FromQuery] int? locationId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _stock.GetMovementsAsync(productId, locationId, page, pageSize, ct);
        return Ok(result);
    }
}
