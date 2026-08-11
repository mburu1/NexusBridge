namespace NexusBridge.Core.Common;

/// <summary>
/// Base type for domain entities identified by a stable Id.
/// </summary>
public abstract class Entity
{
    public Guid Id { get; protected set; }
}
