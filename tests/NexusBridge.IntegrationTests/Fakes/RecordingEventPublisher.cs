using System.Collections.Concurrent;
using NexusBridge.Core.Interfaces;

namespace NexusBridge.IntegrationTests.Fakes;

/// <summary>
/// In-memory <see cref="IEventPublisher"/> double: records every published event instead of
/// publishing to RabbitMQ, so tests can assert on domain events without a live broker.
/// </summary>
public class RecordingEventPublisher : IEventPublisher
{
    private readonly ConcurrentQueue<object> _publishedEvents = new();

    public IReadOnlyCollection<object> PublishedEvents => _publishedEvents.ToArray();

    public Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken) where TEvent : class
    {
        _publishedEvents.Enqueue(@event);
        return Task.CompletedTask;
    }
}
