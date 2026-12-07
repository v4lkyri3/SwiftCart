namespace SwiftCart.Contracts.Events.Payload;

public sealed record OrderConfirmedPayload(
    Guid OrderId,
    Guid UserId
);