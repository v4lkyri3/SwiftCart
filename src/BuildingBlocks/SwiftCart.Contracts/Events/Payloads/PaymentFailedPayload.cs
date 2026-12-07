namespace SwiftCart.Contracts.Events.Payload;


public sealed record PaymentFailedPayload(
    Guid OrderId,
    Guid ReservationId,
    string FailureCode,
    string Reason
);
