using LCR_Application.Common.Results;
using MediatR;

namespace LCR_Application.Common.Messaging;

/// <summary>
/// A request that changes state and returns no value. MediatR finds its handler from this type,
/// so whoever sends a command does not know which class handles it (the Mediator pattern).
/// </summary>
public interface ICommand : IRequest<Result>;

/// <summary>A request that changes state and returns a small result, such as the new id.</summary>
public interface ICommand<TResponse> : IRequest<Result<TResponse>>;

/// <summary>Handles a command that returns no value.</summary>
public interface ICommandHandler<in TCommand> : IRequestHandler<TCommand, Result>
    where TCommand : ICommand;

/// <summary>Handles a command that returns a value.</summary>
public interface ICommandHandler<in TCommand, TResponse> : IRequestHandler<TCommand, Result<TResponse>>
    where TCommand : ICommand<TResponse>;
