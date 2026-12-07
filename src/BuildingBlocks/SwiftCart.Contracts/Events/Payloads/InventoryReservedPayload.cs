namespace SwiftCart.Contracts.Events.Payload;

public sealed record InventoryReservedPayload(
    Guid OrderId,
    Guid ReservationId,
    decimal TotalAmount,
    string Currency
);
