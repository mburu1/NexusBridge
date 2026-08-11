using MediatR;

namespace NexusBridge.Core.Events;

/// <summary>
/// Published when an integration fails and should be routed to the dead-letter queue.
/// </summary>
public record IntegrationFailedEvent(Guid IntegrationId, string Reason) : INotification;
