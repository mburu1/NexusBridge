using MediatR;

namespace NexusBridge.Core.Events;

/// <summary>
/// Published when a protocol transformation and downstream call completes successfully.
/// </summary>
public record IntegrationCompletedEvent(Guid IntegrationId) : INotification;
