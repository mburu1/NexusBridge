using MediatR;

namespace NexusBridge.Core.CQRS;

/// <summary>
/// Marker interface for CQRS read operations dispatched via MediatR.
/// </summary>
public interface IQuery<out TResponse> : IRequest<TResponse>
{
}
