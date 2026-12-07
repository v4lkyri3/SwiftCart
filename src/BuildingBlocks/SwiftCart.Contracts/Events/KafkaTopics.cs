namespace SwiftCart.Contracts.Events;


public static class KafkaTopics
{
    public const string OrderEvents = "swiftcart.order.events.v1";
    public const string InventoryEvents = "swiftcart.inventory.events.v1";
    public const string PaymentEvents = "swiftcart.payment.events.v1";
    public const string DeadLetterQueue = "swiftcart.dlq.v1";
}
