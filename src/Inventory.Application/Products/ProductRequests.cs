namespace Inventory.Application.Products;

public record CreateProductRequest(
    string Sku,
    string Name,
    string? Description,
    int CategoryId,
    decimal UnitCost,
    decimal UnitPrice,
    int ReorderPoint,
    int ReorderQuantity);

public record UpdateProductRequest(
    string Name,
    string? Description,
    int CategoryId,
    decimal UnitCost,
    decimal UnitPrice,
    int ReorderPoint,
    int ReorderQuantity,
    bool IsActive);
