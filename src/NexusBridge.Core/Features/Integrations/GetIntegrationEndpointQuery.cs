using NexusBridge.Core.CQRS;
using NexusBridge.Core.Domain.Integrations;
using NexusBridge.Core.Interfaces;

namespace NexusBridge.Core.Features.Integrations;

/// <summary>
/// Retrieves a single registered integration endpoint by id.
/// </summary>
public record GetIntegrationEndpointQuery(Guid Id) : IQuery<IntegrationEndpoint?>;

public class GetIntegrationEndpointQueryHandler : IQueryHandler<GetIntegrationEndpointQuery, IntegrationEndpoint?>
{
    private readonly IIntegrationRepository _repository;

    public GetIntegrationEndpointQueryHandler(IIntegrationRepository repository)
    {
        _repository = repository;
    }

    public Task<IntegrationEndpoint?> Handle(GetIntegrationEndpointQuery request, CancellationToken cancellationToken) =>
        _repository.GetByIdAsync(request.Id, cancellationToken);
}
