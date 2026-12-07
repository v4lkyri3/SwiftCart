namespace SwiftCart.Contracts.Events.Payload;

public sealed record InventoryReservationFailedPayload(
    Guid OrderId,
    string ReasonCode,
    string Reason
);