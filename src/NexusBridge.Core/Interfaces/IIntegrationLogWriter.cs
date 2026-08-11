namespace NexusBridge.Core.Interfaces;

/// <summary>
/// Persists a record of an integration attempt to the document log store, implemented in Infrastructure.
/// </summary>
public interface IIntegrationLogWriter
{
    Task WriteAsync(Guid integrationId, bool success, string? detail, CancellationToken cancellationToken);
}
