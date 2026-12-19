namespace Inventory.Domain.Entities;

public class SupplierProduct
{
    public int Id { get; set; }

    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public string? SupplierSku { get; set; }
    public decimal UnitCost { get; set; }
    public int LeadTimeDays { get; set; }
    public int MinimumOrderQuantity { get; set; } = 1;
    public bool IsPreferred { get; set; }
}
