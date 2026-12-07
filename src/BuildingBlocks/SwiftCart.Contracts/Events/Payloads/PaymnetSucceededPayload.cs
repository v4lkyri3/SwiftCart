namespace SwiftCart.Contracts.Events.Payload;

public sealed record PaymentSucceededPayload(
    Guid OrderId,
    Guid ReservationId,
    Guid PaymentId,
    decimal AmountCharged,
    string Currency
);
