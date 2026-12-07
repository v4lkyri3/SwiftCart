namespace SwiftCart.Contracts.Events.Payload;

public sealed record InventoryReleasedPayload(
    Guid OrderId,
    Guid ReservationId,
    string Reason
);
