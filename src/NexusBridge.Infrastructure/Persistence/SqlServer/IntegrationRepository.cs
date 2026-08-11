using Microsoft.EntityFrameworkCore;
using NexusBridge.Core.Domain.Integrations;
using NexusBridge.Core.Interfaces;

namespace NexusBridge.Infrastructure.Persistence.SqlServer;

/// <summary>
/// EF Core / SQL Server implementation of <see cref="IIntegrationRepository"/>.
/// </summary>
public class IntegrationRepository : IIntegrationRepository
{
    private readonly NexusBridgeDbContext _dbContext;

    public IntegrationRepository(NexusBridgeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<IntegrationEndpoint?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        _dbContext.IntegrationEndpoints.SingleOrDefaultAsync(e => e.Id == id, cancellationToken);

    public async Task<IReadOnlyList<IntegrationEndpoint>> ListAsync(CancellationToken cancellationToken) =>
        await _dbContext.IntegrationEndpoints.AsNoTracking().ToListAsync(cancellationToken);

    public async Task AddAsync(IntegrationEndpoint endpoint, CancellationToken cancellationToken)
    {
        await _dbContext.IntegrationEndpoints.AddAsync(endpoint, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
