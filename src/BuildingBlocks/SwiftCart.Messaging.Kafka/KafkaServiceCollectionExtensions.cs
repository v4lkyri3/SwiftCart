using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;

namespace SwiftCart.Messaging.Kafka;

public static class KafkaServiceCollectionExtensions
{
    public static IServiceCollection AddKafkaEventPublisher(this IServiceCollection services, string bootstrapServers)
    {
        var config = new ProducerConfig
        {
            BootstrapServers = bootstrapServers,
            Acks = Acks.All,
            EnableIdempotence = true
        };

        services.AddSingleton<IProducer<string,string>>( _ => new ProducerBuilder<string,string>(config).Build());

        services.AddSingleton<IEventPublisher, KafkaEventPublisher>();

        return services;
    }
}