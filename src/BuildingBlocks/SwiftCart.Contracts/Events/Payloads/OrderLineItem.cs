namespace SwiftCart.Contracts.Events.Payload;

public sealed record OrderLineItem(
    Guid ProductId,
    string Sku,
    int Quantity,
    decimal UnitPrice
);