using Inventory.Application.Reference;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class SuppliersController : ControllerBase
{
    private readonly ReferenceDataService _reference;

    public SuppliersController(ReferenceDataService reference)
    {
        _reference = reference;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SupplierDto>>> GetAll(CancellationToken ct)
    {
        return Ok(await _reference.GetSuppliersAsync(ct));
    }
}
