namespace SwiftCart.Contracts.Events.Payload;

public sealed record OrderCancelledPayload(
    Guid OrderId,
    Guid UserId,
    string ReasonCode,
    string? Reason
);