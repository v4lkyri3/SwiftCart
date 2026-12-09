using System.Text.Json;
using Confluent.Kafka;
using SwiftCart.Contracts.Events;
using SwiftCart.Messaging;

namespace SwiftCart.Messaging.Kafka;

public sealed class KafkaEventPublisher : IEventPublisher, IDisposable
{
    private readonly IProducer<string, string> _producer;

    public KafkaEventPublisher(IProducer<string,string> producer)
    {
        _producer = producer;
    }

    public void Dispose() => _producer.Dispose();

    public async Task PublishAsync<TPayload>(string topic, string key, EventEnvelope<TPayload> envelope, CancellationToken ct = default)
    {
        var json = JsonSerializer.Serialize(envelope);
        await PublishRawAsync(topic,key,json,ct);
    }
    public async Task PublishRawAsync(string topic, string key, string json, CancellationToken ct = default)
    {
        var message = new Message<string,string>
        {
            Key = key,
            Value = json
        };

        await _producer.ProduceAsync(topic,message,ct);
    }
}
