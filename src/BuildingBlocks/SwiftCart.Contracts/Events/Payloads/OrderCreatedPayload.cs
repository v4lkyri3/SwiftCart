namespace SwiftCart.Contracts.Events.Payload;

public sealed record OrderCreatedPayload(
    Guid OrderId,
    Guid UserId,
    decimal TotalAmount,
    string Currency,
    IReadOnlyList<OrderLineItem> Items
);