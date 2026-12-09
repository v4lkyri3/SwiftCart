using SwiftCart.Contracts.Events;

namespace SwiftCart.Messaging;

public interface IEventPublisher
{
    Task PublishAsync<TPayload>(
        string topic,
        string key,
        EventEnvelope<TPayload> envelope,
        CancellationToken cancellationToken = default
    );

    Task PublishRawAsync(
        string topic,
        string key,
        string json,
        CancellationToken cancellationToken = default
    );
}
