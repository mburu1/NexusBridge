using MediatR;

namespace NexusBridge.Core.CQRS;

/// <summary>
/// Marker interface for CQRS write operations dispatched via MediatR.
/// </summary>
public interface ICommand : IRequest
{
}

/// <summary>
/// Marker interface for CQRS write operations that return a result.
/// </summary>
public interface ICommand<out TResponse> : IRequest<TResponse>
{
}
