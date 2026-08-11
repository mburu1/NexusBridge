using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NexusBridge.Core.Interfaces;
using NexusBridge.Infrastructure.Messaging.RabbitMq;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace NexusBridge.Infrastructure.Messaging.DeadLetter;

/// <summary>
/// Consumes messages that landed on the dead-letter queue after repeated integration failures,
/// recording each occurrence for reconciliation and alerting.
/// </summary>
public class DeadLetterHandler : BackgroundService
{
    private readonly RabbitMqConnectionProvider _connectionProvider;
    private readonly RabbitMqOptions _options;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<DeadLetterHandler> _logger;

    public DeadLetterHandler(
        RabbitMqConnectionProvider connectionProvider,
        IOptions<RabbitMqOptions> options,
        IServiceScopeFactory scopeFactory,
        ILogger<DeadLetterHandler> logger)
    {
        _connectionProvider = connectionProvider;
        _options = options.Value;
        _scopeFactory = scopeFactory;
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
                _logger.LogWarning("Dead-lettered {EventType}: {Message}", deliverEventArgs.BasicProperties.Type, message);

                using var scope = _scopeFactory.CreateScope();
                var logWriter = scope.ServiceProvider.GetRequiredService<IIntegrationLogWriter>();
                await logWriter.WriteAsync(TryExtractIntegrationId(message) ?? Guid.Empty, success: false, detail: message, stoppingToken);

                await channel.BasicAckAsync(deliverEventArgs.DeliveryTag, multiple: false, stoppingToken);
            };

            await channel.BasicConsumeAsync(_options.DeadLetterQueueName, autoAck: false, consumer, stoppingToken);

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Expected during graceful shutdown, whether it's the trailing wait, an in-flight
            // WaitUntilReadyAsync retry, or connection setup that got interrupted.
        }
    }

    /// <summary>
    /// Every event published via <see cref="RabbitMqPublisher"/> is a record carrying an
    /// "IntegrationId" property (see <c>IntegrationCompletedEvent</c>, <c>IntegrationFailedEvent</c>,
    /// <c>IntegrationEndpointRegisteredEvent</c>); pull it out so the audit log entry can be traced
    /// back to the endpoint it concerns instead of recording an empty id.
    /// </summary>
    private static Guid? TryExtractIntegrationId(string json)
    {
        try
        {
            using var document = JsonDocument.Parse(json);
            if (document.RootElement.TryGetProperty("IntegrationId", out var property) && property.TryGetGuid(out var id))
            {
                return id;
            }
        }
        catch (JsonException)
        {
            // Not a JSON object we recognize; fall back to Guid.Empty.
        }

        return null;
    }
}
