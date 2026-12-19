namespace Inventory.Application.Products;

public record ProductDto(
    int Id,
    string Sku,
    string Name,
    string? Description,
    int CategoryId,
    string CategoryName,
    decimal UnitCost,
    decimal UnitPrice,
    int ReorderPoint,
    int ReorderQuantity,
    bool IsActive);
