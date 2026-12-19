namespace Inventory.Domain.Entities;

public class StockMovement
{
    public long Id { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int LocationId { get; set; }
    public Location Location { get; set; } = null!;

    public MovementType Type { get; set; }
    public int QuantityChange { get; set; }

    public string? ReferenceType { get; set; }
    public int? ReferenceId { get; set; }
    public string? Note { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
}
