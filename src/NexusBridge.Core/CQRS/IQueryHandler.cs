using MediatR;

namespace NexusBridge.Core.CQRS;

/// <summary>
/// Marker interface for handlers of <see cref="IQuery{TResponse}"/>.
/// </summary>
public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
}
