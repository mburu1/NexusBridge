using MediatR;

namespace NexusBridge.Core.Events;

/// <summary>
/// Published when a new integration endpoint is registered. Distinct from
/// <see cref="IntegrationCompletedEvent"/>, which signals a transformation/downstream call outcome
/// rather than a configuration change.
/// </summary>
public record IntegrationEndpointRegisteredEvent(Guid IntegrationId, string Name) : INotification;
