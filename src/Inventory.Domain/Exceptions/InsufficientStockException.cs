namespace Inventory.Domain.Exceptions;

public class InsufficientStockException : Exception
{
    public int Available { get; }
    public int Requested { get; }

    public InsufficientStockException(int available, int requested)
        : base($"Insufficient stock: {available} available, {requested} requested.")
    {
        Available = available;
        Requested = requested;
    }
}
