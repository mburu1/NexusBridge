using NexusBridge.Services.Contracts;

namespace NexusBridge.Services.Adapters;

/// <summary>
/// Converts a request between two wire protocols within the adapter engine pipeline.
/// </summary>
public interface IProtocolAdapter
{
    Task<TransformationResult> TransformAsync(TransformationRequest request, CancellationToken cancellationToken);
}
