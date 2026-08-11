using MediatR;

namespace NexusBridge.Core.CQRS;

/// <summary>
/// Marker interface for handlers of <see cref="ICommand"/>.
/// </summary>
public interface ICommandHandler<in TCommand> : IRequestHandler<TCommand>
    where TCommand : ICommand
{
}

/// <summary>
/// Marker interface for handlers of <see cref="ICommand{TResponse}"/>.
/// </summary>
public interface ICommandHandler<in TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
}
