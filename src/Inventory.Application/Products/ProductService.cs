using System.Linq.Expressions;
using Inventory.Application.Abstractions;
using Inventory.Application.Common;
using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Application.Products;

public class ProductService
{
    private readonly IInventoryDbContext _db;

    public ProductService(IInventoryDbContext db)
    {
        _db = db;
    }

    private static readonly Expression<Func<Product, ProductDto>> ToDto = p => new ProductDto(
        p.Id,
        p.Sku,
        p.Name,
        p.Description,
        p.CategoryId,
        p.Category.Name,
        p.UnitCost,
        p.UnitPrice,
        p.ReorderPoint,
        p.ReorderQuantity,
        p.IsActive);

        public async Task<PagedResult<ProductDto>> GetPagedAsync(
        string? search, int? categoryId, bool includeInactive, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.Products.AsNoTracking().AsQueryable();
        if (!includeInactive)
        {
            query = query.Where(p => p.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.Sku.Contains(term) || p.Name.Contains(term));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(p => p.Sku)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(ToDto)
            .ToListAsync(ct);

        return new PagedResult<ProductDto>(items, page, pageSize, total);
    }

    public async Task<ProductDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await _db.Products
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(ToDto)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken ct)
    {
        var sku = request.Sku.Trim().ToUpperInvariant();

        await EnsureCategoryExistsAsync(request.CategoryId, ct);

        if (await _db.Products.AnyAsync(p => p.Sku == sku, ct))
        {
            throw new ConflictException($"A product with SKU '{sku}' already exists.");
        }

        var product = new Product
        {
            Sku = sku,
            Name = request.Name.Trim(),
            Description = CleanOptional(request.Description),
            CategoryId = request.CategoryId,
            UnitCost = request.UnitCost,
            UnitPrice = request.UnitPrice,
            ReorderPoint = request.ReorderPoint,
            ReorderQuantity = request.ReorderQuantity
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync(ct);

        return (await GetByIdAsync(product.Id, ct))!;
    }

    public async Task<ProductDto> UpdateAsync(int id, UpdateProductRequest request, CancellationToken ct)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id, ct)
            ?? throw new NotFoundException($"Product {id} was not found.");

        await EnsureCategoryExistsAsync(request.CategoryId, ct);

        product.Name = request.Name.Trim();
        product.Description = CleanOptional(request.Description);
        product.CategoryId = request.CategoryId;
        product.UnitCost = request.UnitCost;
        product.UnitPrice = request.UnitPrice;
        product.ReorderPoint = request.ReorderPoint;
        product.ReorderQuantity = request.ReorderQuantity;
        product.IsActive = request.IsActive;

        await _db.SaveChangesAsync(ct);

        return (await GetByIdAsync(id, ct))!;
    }

    public async Task DeactivateAsync(int id, CancellationToken ct)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id, ct)
            ?? throw new NotFoundException($"Product {id} was not found.");

        product.IsActive = false;
        await _db.SaveChangesAsync(ct);
    }

    private async Task EnsureCategoryExistsAsync(int categoryId, CancellationToken ct)
    {
        if (!await _db.Categories.AnyAsync(c => c.Id == categoryId, ct))
        {
            throw new BadRequestException($"Category {categoryId} does not exist.");
        }
    }

    private static string? CleanOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
