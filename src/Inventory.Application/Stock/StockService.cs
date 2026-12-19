using System.Linq.Expressions;
using Inventory.Application.Abstractions;
using Inventory.Application.Common;
using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Application.Stock;

public class StockService
{
    private readonly IInventoryDbContext _db;

    public StockService(IInventoryDbContext db)
    {
        _db = db;
    }

    private static readonly Expression<Func<StockLevel, StockLevelDto>> ToLevelDto = s => new StockLevelDto(
        s.ProductId,
        s.Product.Sku,
        s.Product.Name,
        s.Product.Category.Name,
        s.LocationId,
        s.Location.Code,
        s.Location.Name,
        s.QuantityOnHand,
        s.Product.ReorderPoint,
        s.QuantityOnHand <= s.Product.ReorderPoint,
        s.QuantityOnHand * s.Product.UnitCost);

    public async Task<PagedResult<StockLevelDto>> GetLevelsAsync(
        int? locationId, int? productId, string? search, bool lowStockOnly,
        int page, int pageSize, CancellationToken ct)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.StockLevels
            .AsNoTracking()
            .Where(s => s.Product.IsActive);

        if (locationId.HasValue)
        {
            query = query.Where(s => s.LocationId == locationId.Value);
        }

        if (productId.HasValue)
        {
            query = query.Where(s => s.ProductId == productId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(s => s.Product.Sku.Contains(term) || s.Product.Name.Contains(term));
        }

        if (lowStockOnly)
        {
            query = query.Where(s => s.QuantityOnHand <= s.Product.ReorderPoint);
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(s => s.Product.Sku)
            .ThenBy(s => s.Location.Code)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(ToLevelDto)
            .ToListAsync(ct);

        return new PagedResult<StockLevelDto>(items, page, pageSize, total);
    }

    public async Task<PagedResult<StockMovementDto>> GetMovementsAsync(
        int productId, int? locationId, int page, int pageSize, CancellationToken ct)
    {
        if (!await _db.Products.AnyAsync(p => p.Id == productId, ct))
        {
            throw new NotFoundException($"Product {productId} was not found.");
        }

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.StockMovements
            .AsNoTracking()
            .Where(m => m.ProductId == productId);

        if (locationId.HasValue)
        {
            query = query.Where(m => m.LocationId == locationId.Value);
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(m => m.CreatedAtUtc)
            .ThenByDescending(m => m.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(m => new StockMovementDto(
                m.Id,
                m.ProductId,
                m.Product.Sku,
                m.LocationId,
                m.Location.Code,
                m.Type,
                m.QuantityChange,
                m.ReferenceType,
                m.ReferenceId,
                m.Note,
                m.CreatedAtUtc,
                m.CreatedBy))
            .ToListAsync(ct);

        return new PagedResult<StockMovementDto>(items, page, pageSize, total);
    }
}
