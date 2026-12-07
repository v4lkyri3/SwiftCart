using Confluent.Kafka;
using SwiftCart.Contracts.Events;
using SwiftCart.Contracts.Events.Payload;
using SwiftCart.Messaging.Kafka;

var config = new ProducerConfig
{
    BootstrapServers="localhost:9092",
    Acks = Acks.All,
    EnableIdempotence = true
};

using var producer = new ProducerBuilder<string,string>(config).Build();

var publisher = new KafkaEventPublisher(producer);

var orderId = Guid.NewGuid();

var payload = new OrderCreatedPayload
(
    orderId,
    Guid.NewGuid(),
    100m,
    "INR",
    new List<OrderLineItem> { new( Guid.NewGuid(),"SKU-1",2,50m)}
);

var envelope = new EventEnvelope<OrderCreatedPayload>(
    Guid.NewGuid(),
    EventNames.OrderCreated,
    1,
    DateTime.UtcNow,
    Guid.NewGuid().ToString(),
    payload
);

await publisher.PublishAsync(KafkaTopics.OrderEvents, orderId.ToString(),envelope);

Console.WriteLine($"Published the order {orderId}");