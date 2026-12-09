namespace SwiftCart.OrderService.Entities;

public enum OrderStatus
{
    Pending = 0,
    InventoryReserved = 1,
    Paid = 2,
    Confirmed = 3,
    Cancelled = 4,
    Failed = 5
}