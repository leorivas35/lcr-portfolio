using FluentValidation;
using LCR_Application;
using LCR_Application.Common.Behaviors;
using LCR_Application.Common.Messaging;
using LCR_Application.Common.Results;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace LCR_UnitTests.Application;

/// <summary>The MediatR registrations and the behaviors that run around every handler.</summary>
public sealed class MediatorPipelineTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    // MediatR reports a missing handler only when the request is sent, so check them all here.
    [Fact]
    public void Every_command_and_query_has_exactly_one_handler()
    {
        var services = new ServiceCollection().AddApplication();
        var requests = typeof(DependencyInjection).Assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } && t.IsAssignableTo(typeof(IBaseRequest)))
            .ToList();

        Assert.NotEmpty(requests);
        Assert.All(requests, request =>
        {
            var response = request.GetInterfaces()
                .Single(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequest<>))
                .GetGenericArguments()[0];
            var handler = typeof(IRequestHandler<,>).MakeGenericType(request, response);

            Assert.Single(services, s => s.ServiceType == handler);
        });
    }

    [Fact]
    public void Logging_wraps_validation()
    {
        var behaviors = new ServiceCollection().AddApplication()
            .Where(s => s.ServiceType == typeof(IPipelineBehavior<,>))
            .Select(s => s.ImplementationType);

        Assert.Equal([typeof(LoggingBehavior<,>), typeof(ValidationBehavior<,>)], behaviors);
    }

    [Fact]
    public async Task An_invalid_command_without_a_value_stops_before_the_handler()
    {
        await AssertInvalidStopsAsync<PlainCommand, Result>(new PlainCommand(""), new NameValidator<PlainCommand>());
    }

    [Fact]
    public async Task An_invalid_command_with_a_value_stops_before_the_handler()
    {
        await AssertInvalidStopsAsync<ValueCommand, Result<Guid>>(new ValueCommand(""), new NameValidator<ValueCommand>());
    }

    [Fact]
    public async Task A_valid_command_reaches_the_handler()
    {
        var expected = Result.Success(Guid.NewGuid());
        var behavior = new ValidationBehavior<ValueCommand, Result<Guid>>([new NameValidator<ValueCommand>()]);

        var result = await behavior.Handle(new ValueCommand("Leo"), _ => Task.FromResult(expected), Ct);

        Assert.Same(expected, result);
    }

    private static async Task AssertInvalidStopsAsync<TRequest, TResponse>(TRequest request, IValidator<TRequest> validator)
        where TRequest : notnull
        where TResponse : Result, IFailureFactory<TResponse>
    {
        var behavior = new ValidationBehavior<TRequest, TResponse>([validator]);

        var result = await behavior.Handle(request, _ => throw new InvalidOperationException("The handler ran."), Ct);

        Assert.Equal(ErrorType.Validation, result.Error.Type);
        Assert.Equal("Name", Assert.Single(result.Error.ValidationErrors!).PropertyName);
    }

    private interface INamed
    {
        string Name { get; }
    }

    private sealed record PlainCommand(string Name) : ICommand, INamed;

    private sealed record ValueCommand(string Name) : ICommand<Guid>, INamed;

    private sealed class NameValidator<T> : AbstractValidator<T>
        where T : INamed
    {
        public NameValidator()
        {
            RuleFor(c => c.Name).NotEmpty();
        }
    }
}
