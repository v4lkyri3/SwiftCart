namespace SwiftCart.Contracts.Events;

public static class EventNames
{
    public const string OrderCreated = "OrderCreated";
    public const string OrderConfirmed = "OrderConfirmed";
    public const string OrderCancelled = "OrderCancelled";

    public const string InventoryReserved = "InventoryReserved";
    public const string InventoryReservationFailed = "InventoryReservationFailed";
    public const string InventoryReleased = "InventoryReleased";

    public const string PaymentSucceeded = "PaymentSucceeded";
    public const string PaymentFailed = "PaymentFailed";
}