using NexusBridge.Core.Interfaces;

namespace NexusBridge.Infrastructure.Persistence.Mongo;

/// <summary>
/// MongoDB implementation of <see cref="IIntegrationLogWriter"/>.
/// </summary>
public class MongoIntegrationLogWriter : IIntegrationLogWriter
{
    private readonly IntegrationLogContext _logContext;

    public MongoIntegrationLogWriter(IntegrationLogContext logContext)
    {
        _logContext = logContext;
    }

    public Task WriteAsync(Guid integrationId, bool success, string? detail, CancellationToken cancellationToken) =>
        _logContext.Logs.InsertOneAsync(
            new IntegrationLogEntry
            {
                IntegrationId = integrationId,
                Success = success,
                Detail = detail,
                TimestampUtc = DateTimeOffset.UtcNow
            },
            options: null,
            cancellationToken: cancellationToken);
}
