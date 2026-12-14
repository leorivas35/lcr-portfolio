using System.Diagnostics;
using LCR_Application.Common.Messaging;
using LCR_Application.Common.Results;
using Microsoft.Extensions.Logging;

namespace LCR_Application.Common.Behaviors;

/// <summary>
/// Logs the start, the outcome and the duration of every request. It is the outermost
/// decorator, so it also sees validation failures. Request bodies are not logged,
/// because they can hold personal data.
/// </summary>
internal static partial class RequestLog
{
    [LoggerMessage(EventId = 1000, Level = LogLevel.Information, Message = "Handling {RequestName}")]
    public static partial void Handling(ILogger logger, string requestName);

    [LoggerMessage(EventId = 1001, Level = LogLevel.Information, Message = "Handled {RequestName} in {ElapsedMs} ms")]
    public static partial void Handled(ILogger logger, string requestName, long elapsedMs);

    [LoggerMessage(EventId = 1002, Level = LogLevel.Warning, Message = "{RequestName} failed in {ElapsedMs} ms with {ErrorType} {ErrorCode}: {ErrorMessage}")]
    public static partial void Failed(ILogger logger, string requestName, long elapsedMs, ErrorType errorType, string errorCode, string errorMessage);

    [LoggerMessage(EventId = 1003, Level = LogLevel.Error, Message = "{RequestName} threw after {ElapsedMs} ms")]
    public static partial void Threw(ILogger logger, Exception exception, string requestName, long elapsedMs);

    public static async Task<TResult> RunAsync<TResult>(ILogger logger, string requestName, Func<Task<TResult>> handle)
        where TResult : Result
    {
        Handling(logger, requestName);
        var stopwatch = Stopwatch.StartNew();

        try
        {
            var result = await handle();
            var elapsed = stopwatch.ElapsedMilliseconds;

            if (result.IsSuccess)
            {
                Handled(logger, requestName, elapsed);
            }
            else
            {
                Failed(logger, requestName, elapsed, result.Error.Type, result.Error.Code, result.Error.Message);
            }

            return result;
        }
        catch (Exception ex)
        {
            Threw(logger, ex, requestName, stopwatch.ElapsedMilliseconds);
            throw;
        }
    }

    /// <summary>"CreateProfile.Command" rather than just "Command".</summary>
    public static string NameOf<TRequest>() =>
        typeof(TRequest).DeclaringType is { } outer ? $"{outer.Name}.{typeof(TRequest).Name}" : typeof(TRequest).Name;
}

internal sealed class LoggingCommandHandlerDecorator<TCommand>(
    ICommandHandler<TCommand> inner,
    ILogger<LoggingCommandHandlerDecorator<TCommand>> logger)
    : ICommandHandler<TCommand>
    where TCommand : ICommand
{
    public Task<Result> HandleAsync(TCommand command, CancellationToken cancellationToken = default) =>
        RequestLog.RunAsync(logger, RequestLog.NameOf<TCommand>(), () => inner.HandleAsync(command, cancellationToken));
}

internal sealed class LoggingCommandHandlerDecorator<TCommand, TResponse>(
    ICommandHandler<TCommand, TResponse> inner,
    ILogger<LoggingCommandHandlerDecorator<TCommand, TResponse>> logger)
    : ICommandHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    public Task<Result<TResponse>> HandleAsync(TCommand command, CancellationToken cancellationToken = default) =>
        RequestLog.RunAsync(logger, RequestLog.NameOf<TCommand>(), () => inner.HandleAsync(command, cancellationToken));
}

internal sealed class LoggingQueryHandlerDecorator<TQuery, TResponse>(
    IQueryHandler<TQuery, TResponse> inner,
    ILogger<LoggingQueryHandlerDecorator<TQuery, TResponse>> logger)
    : IQueryHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    public Task<Result<TResponse>> HandleAsync(TQuery query, CancellationToken cancellationToken = default) =>
        RequestLog.RunAsync(logger, RequestLog.NameOf<TQuery>(), () => inner.HandleAsync(query, cancellationToken));
}
