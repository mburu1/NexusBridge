using Microsoft.Extensions.Logging;
using NexusBridge.Core.Common;
using NexusBridge.Core.CQRS;
using NexusBridge.Core.Domain.Integrations;
using NexusBridge.Core.Events;
using NexusBridge.Core.Interfaces;

namespace NexusBridge.Core.Features.Integrations;

/// <summary>
/// Registers a new integration endpoint the gateway can route traffic to.
/// </summary>
public record RegisterIntegrationEndpointCommand(string Name, ProtocolType Protocol, string Address)
    : ICommand<Result<IntegrationEndpoint>>;

public class RegisterIntegrationEndpointCommandHandler
    : ICommandHandler<RegisterIntegrationEndpointCommand, Result<IntegrationEndpoint>>
{
    private readonly IIntegrationRepository _repository;
    private readonly IEventPublisher _eventPublisher;
    private readonly ILogger<RegisterIntegrationEndpointCommandHandler> _logger;

    public RegisterIntegrationEndpointCommandHandler(
        IIntegrationRepository repository,
        IEventPublisher eventPublisher,
        ILogger<RegisterIntegrationEndpointCommandHandler> logger)
    {
        _repository = repository;
        _eventPublisher = eventPublisher;
        _logger = logger;
    }

    public async Task<Result<IntegrationEndpoint>> Handle(RegisterIntegrationEndpointCommand request, CancellationToken cancellationToken)
    {
        var creation = IntegrationEndpoint.Create(request.Name, request.Protocol, request.Address);
        if (creation.IsFailure)
        {
            return creation;
        }

        var endpoint = creation.Value;
        await _repository.AddAsync(endpoint, cancellationToken);

        // The endpoint is already durably persisted at this point. Publishing is a best-effort
        // side notification, not part of the registration's correctness — losing it to a
        // momentarily (or entirely) unreachable broker must not turn an already-successful write
        // into a 500 that tells the caller nothing was saved when it actually was.
        try
        {
            await _eventPublisher.PublishAsync(new IntegrationEndpointRegisteredEvent(endpoint.Id, endpoint.Name), cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Registered {IntegrationId} but failed to publish {Event}", endpoint.Id, nameof(IntegrationEndpointRegisteredEvent));
        }

        return Result.Success(endpoint);
    }
}
