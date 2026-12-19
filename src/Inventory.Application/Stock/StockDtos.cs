using Inventory.Domain.Entities;

namespace Inventory.Application.Stock;

public record StockLevelDto(
    int ProductId,
    string Sku,
    string ProductName,
    string CategoryName,
    int LocationId,
    string LocationCode,
    string LocationName,
    int QuantityOnHand,
    int ReorderPoint,
    bool IsLowStock,
    decimal StockValue);

public record StockMovementDto(
    long Id,
    int ProductId,
    string Sku,
    int LocationId,
    string LocationCode,
    MovementType Type,
    int QuantityChange,
    string? ReferenceType,
    int? ReferenceId,
    string? Note,
    DateTime CreatedAtUtc,
    string? CreatedBy);
