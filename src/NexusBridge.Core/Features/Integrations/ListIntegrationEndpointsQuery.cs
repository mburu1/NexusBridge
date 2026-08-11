using NexusBridge.Core.CQRS;
using NexusBridge.Core.Domain.Integrations;
using NexusBridge.Core.Interfaces;

namespace NexusBridge.Core.Features.Integrations;

/// <summary>
/// Lists every registered integration endpoint.
/// </summary>
public record ListIntegrationEndpointsQuery : IQuery<IReadOnlyList<IntegrationEndpoint>>;

public class ListIntegrationEndpointsQueryHandler : IQueryHandler<ListIntegrationEndpointsQuery, IReadOnlyList<IntegrationEndpoint>>
{
    private readonly IIntegrationRepository _repository;

    public ListIntegrationEndpointsQueryHandler(IIntegrationRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<IntegrationEndpoint>> Handle(ListIntegrationEndpointsQuery request, CancellationToken cancellationToken) =>
        _repository.ListAsync(cancellationToken);
}
