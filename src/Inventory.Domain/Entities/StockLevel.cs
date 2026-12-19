using Inventory.Domain.Exceptions;

namespace Inventory.Domain.Entities;

public class StockLevel
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int LocationId { get; set; }
    public Location Location { get; set; } = null!;

    public int QuantityOnHand { get; private set; }

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public void Apply(int quantityChange)
    {
        var newQuantity = QuantityOnHand + quantityChange;

        if (newQuantity < 0)
        {
            throw new InsufficientStockException(QuantityOnHand, -quantityChange);
        }

        QuantityOnHand = newQuantity;
    }
}
