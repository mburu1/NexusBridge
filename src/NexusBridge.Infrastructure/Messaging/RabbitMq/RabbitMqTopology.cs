using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace NexusBridge.Infrastructure.Messaging.RabbitMq;

/// <summary>
/// Declares the exchanges, queues, and dead-letter bindings the integration event pipeline relies on.
/// </summary>
public static class RabbitMqTopology
{
    public static async Task DeclareAsync(IChannel channel, RabbitMqOptions options, CancellationToken cancellationToken)
    {
        await channel.ExchangeDeclareAsync(options.DeadLetterExchangeName, ExchangeType.Fanout, durable: true, cancellationToken: cancellationToken);
        await channel.QueueDeclareAsync(options.DeadLetterQueueName, durable: true, exclusive: false, autoDelete: false, cancellationToken: cancellationToken);
        await channel.QueueBindAsync(options.DeadLetterQueueName, options.DeadLetterExchangeName, routingKey: string.Empty, cancellationToken: cancellationToken);

        await channel.ExchangeDeclareAsync(options.ExchangeName, ExchangeType.Fanout, durable: true, cancellationToken: cancellationToken);
        await channel.QueueDeclareAsync(
            options.QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: new Dictionary<string, object?>
            {
                ["x-dead-letter-exchange"] = options.DeadLetterExchangeName
            },
            cancellationToken: cancellationToken);
        await channel.QueueBindAsync(options.QueueName, options.ExchangeName, routingKey: string.Empty, cancellationToken: cancellationToken);
    }
}
