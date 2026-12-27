using FluentValidation;
using LCR_Application.Common.Results;
using MediatR;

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

/// <summary>
/// Validates every request sent through MediatR. A pipeline behavior wraps the handler: calling
/// <c>next</c> continues to it, and returning without calling <c>next</c> stops the request here.
/// </summary>
internal sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : Result, IFailureFactory<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var error = await RequestValidator.ValidateAsync(validators, request, cancellationToken);
        return error is null ? await next(cancellationToken) : TResponse.Failure(error);
    }
}
