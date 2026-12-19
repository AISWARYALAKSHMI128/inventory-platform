namespace Inventory.Application.Reference;

public record CategoryDto(int Id, string Name, string? Description, int ActiveProductCount);

public record LocationDto(int Id, string Code, string Name, string City, string Province, bool IsActive);

public record SupplierDto(
    int Id,
    string Name,
    string? ContactEmail,
    string? Phone,
    string? City,
    string? Province,
    bool IsActive,
    int ProductCount);
