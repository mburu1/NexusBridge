using MongoDB.Driver;

namespace NexusBridge.Infrastructure.Persistence.Mongo;

/// <summary>
/// MongoDB context backing the document (integration log) side of the polyglot persistence layer.
/// </summary>
public class IntegrationLogContext
{
    public const string LogsCollectionName = "integration_logs";

    public IntegrationLogContext(IMongoDatabase database)
    {
        Database = database;
    }

    public IMongoDatabase Database { get; }

    public IMongoCollection<IntegrationLogEntry> Logs => Database.GetCollection<IntegrationLogEntry>(LogsCollectionName);
}
