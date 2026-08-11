namespace NexusBridge.Core.Interfaces;

/// <summary>
/// Publishes integration domain events to the message bus, implemented in Infrastructure.
/// </summary>
public interface IEventPublisher
{
    Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken) where TEvent : class;
}
