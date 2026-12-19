using Inventory.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Application.Reference;

public class ReferenceDataService
{
    private readonly IInventoryDbContext _db;

    public ReferenceDataService(IInventoryDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken ct)
    {
        return await _db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto(
                c.Id,
                c.Name,
                c.Description,
                c.Products.Count(p => p.IsActive)))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<LocationDto>> GetLocationsAsync(CancellationToken ct)
    {
        return await _db.Locations
            .AsNoTracking()
            .OrderBy(l => l.Code)
            .Select(l => new LocationDto(l.Id, l.Code, l.Name, l.City, l.Province, l.IsActive))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<SupplierDto>> GetSuppliersAsync(CancellationToken ct)
    {
        return await _db.Suppliers
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .Select(s => new SupplierDto(
                s.Id,
                s.Name,
                s.ContactEmail,
                s.Phone,
                s.City,
                s.Province,
                s.IsActive,
                s.SupplierProducts.Count))
            .ToListAsync(ct);
    }
}
