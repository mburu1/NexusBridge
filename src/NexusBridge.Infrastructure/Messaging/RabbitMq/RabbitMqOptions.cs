namespace NexusBridge.Infrastructure.Messaging.RabbitMq;

/// <summary>
/// Strongly typed RabbitMQ configuration bound from the RabbitMq appsettings section.
/// </summary>
public class RabbitMqOptions
{
    public const string SectionName = "RabbitMq";

    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";

    public string ExchangeName { get; set; } = "nexusbridge.integrations";
    public string QueueName { get; set; } = "nexusbridge.integrations.events";

    public string DeadLetterExchangeName { get; set; } = "nexusbridge.integrations.dlx";
    public string DeadLetterQueueName { get; set; } = "nexusbridge.integrations.events.dead-letter";
}
