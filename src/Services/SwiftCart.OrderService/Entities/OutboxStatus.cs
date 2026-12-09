namespace SwiftCart.OrderService.Entities;

public enum OutboxStatus
{
    Pending = 0,
    Published = 1,
    Poisoned = 2
}