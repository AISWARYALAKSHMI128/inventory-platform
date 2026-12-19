using Inventory.Application.Reference;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class LocationsController : ControllerBase
{
    private readonly ReferenceDataService _reference;

    public LocationsController(ReferenceDataService reference)
    {
        _reference = reference;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<LocationDto>>> GetAll(CancellationToken ct)
    {
        return Ok(await _reference.GetLocationsAsync(ct));
    }
}
