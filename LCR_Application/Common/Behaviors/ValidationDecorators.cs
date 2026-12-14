using FluentValidation;
using LCR_Application.Common.Messaging;
using LCR_Application.Common.Results;

namespace LCR_Application.Common.Behaviors;

/// <summary>
/// Runs every FluentValidation validator registered for the request before the handler.
/// When any rule fails, the handler is skipped and a Validation error is returned.
/// </summary>
internal static class RequestValidator
{
    public static async Task<Error?> ValidateAsync<TRequest>(
        IEnumerable<IValidator<TRequest>> validators,
        TRequest request,
        CancellationToken cancellationToken)
    {
        var context = new ValidationContext<TRequest>(request);
        var errors = new List<ValidationError>();

        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(context, cancellationToken);
            errors.AddRange(result.Errors.Select(f => new ValidationError(f.PropertyName, f.ErrorMessage)));
        }

        return errors.Count == 0 ? null : Error.Validation(errors);
    }
}

internal sealed class ValidationCommandHandlerDecorator<TCommand>(
    ICommandHandler<TCommand> inner,
    IEnumerable<IValidator<TCommand>> validators)
    : ICommandHandler<TCommand>
    where TCommand : ICommand
{
    public async Task<Result> HandleAsync(TCommand command, CancellationToken cancellationToken = default)
    {
        var error = await RequestValidator.ValidateAsync(validators, command, cancellationToken);
        return error is null ? await inner.HandleAsync(command, cancellationToken) : Result.Failure(error);
    }
}

internal sealed class ValidationCommandHandlerDecorator<TCommand, TResponse>(
    ICommandHandler<TCommand, TResponse> inner,
    IEnumerable<IValidator<TCommand>> validators)
    : ICommandHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    public async Task<Result<TResponse>> HandleAsync(TCommand command, CancellationToken cancellationToken = default)
    {
        var error = await RequestValidator.ValidateAsync(validators, command, cancellationToken);
        return error is null ? await inner.HandleAsync(command, cancellationToken) : Result<TResponse>.Failure(error);
    }
}

internal sealed class ValidationQueryHandlerDecorator<TQuery, TResponse>(
    IQueryHandler<TQuery, TResponse> inner,
    IEnumerable<IValidator<TQuery>> validators)
    : IQueryHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    public async Task<Result<TResponse>> HandleAsync(TQuery query, CancellationToken cancellationToken = default)
    {
        var error = await RequestValidator.ValidateAsync(validators, query, cancellationToken);
        return error is null ? await inner.HandleAsync(query, cancellationToken) : Result<TResponse>.Failure(error);
    }
}
