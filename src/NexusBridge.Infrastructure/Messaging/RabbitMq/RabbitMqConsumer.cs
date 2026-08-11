using System.Text;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace NexusBridge.Infrastructure.Messaging.RabbitMq;

/// <summary>
/// Background consumer that reads integration events off the RabbitMQ queue and acknowledges or
/// rejects them, letting the broker route rejected messages to the dead-letter exchange.
/// </summary>
public class RabbitMqConsumer : BackgroundService
{
    private readonly RabbitMqConnectionProvider _connectionProvider;
    private readonly RabbitMqOptions _options;
    private readonly ILogger<RabbitMqConsumer> _logger;

    public RabbitMqConsumer(
        RabbitMqConnectionProvider connectionProvider,
        IOptions<RabbitMqOptions> options,
        ILogger<RabbitMqConsumer> logger)
    {
        _connectionProvider = connectionProvider;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await _connectionProvider.WaitUntilReadyAsync(_logger, stoppingToken);

            var connection = await _connectionProvider.GetConnectionAsync(stoppingToken);
            await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

            var consumer = new AsyncEventingBasicConsumer(channel);
            consumer.ReceivedAsync += async (_, deliverEventArgs) =>
            {
                var message = Encoding.UTF8.GetString(deliverEventArgs.Body.Span);

                try
                {
                    _logger.LogInformation("Received {EventType} from {Queue}: {Message}",
                        deliverEventArgs.BasicProperties.Type, _options.QueueName, message);

                    await channel.BasicAckAsync(deliverEventArgs.DeliveryTag, multiple: false, stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to process message from {Queue}; routing to dead-letter queue", _options.QueueName);
                    await channel.BasicNackAsync(deliverEventArgs.DeliveryTag, multiple: false, requeue: false, stoppingToken);
                }
            };

            await channel.BasicConsumeAsync(_options.QueueName, autoAck: false, consumer, stoppingToken);

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Expected during graceful shutdown, whether it's the trailing wait, an in-flight
            // WaitUntilReadyAsync retry, or connection setup that got interrupted.
        }
    }
}
