using NexusBridge.Core.Domain.Integrations;

namespace NexusBridge.Core.Interfaces;

/// <summary>
/// Persistence contract for <see cref="IntegrationEndpoint"/> aggregates, implemented in Infrastructure.
/// </summary>
public interface IIntegrationRepository
{
    Task<IntegrationEndpoint?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<IntegrationEndpoint>> ListAsync(CancellationToken cancellationToken);
    Task AddAsync(IntegrationEndpoint endpoint, CancellationToken cancellationToken);
}
