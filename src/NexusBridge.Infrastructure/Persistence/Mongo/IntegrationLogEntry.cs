using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace NexusBridge.Infrastructure.Persistence.Mongo;

/// <summary>
/// A single recorded integration attempt, written to MongoDB for auditing and reconciliation.
/// </summary>
public class IntegrationLogEntry
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public Guid IntegrationId { get; set; }
    public bool Success { get; set; }
    public string? Detail { get; set; }
    public DateTimeOffset TimestampUtc { get; set; }
}
