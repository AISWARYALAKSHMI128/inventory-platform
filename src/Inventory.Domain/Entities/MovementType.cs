namespace Inventory.Domain.Entities;

public enum MovementType
{
    PurchaseReceipt = 1,
    Sale = 2,
    SaleCancellation = 3,
    TransferOut = 4,
    TransferIn = 5,
    Adjustment = 6,
    Return = 7
}
