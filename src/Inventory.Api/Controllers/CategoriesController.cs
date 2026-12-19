using Inventory.Application.Reference;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ReferenceDataService _reference;

    public CategoriesController(ReferenceDataService reference)
    {
        _reference = reference;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetAll(CancellationToken ct)
    {
        return Ok(await _reference.GetCategoriesAsync(ct));
    }
}
