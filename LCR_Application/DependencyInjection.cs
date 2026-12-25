using System.Reflection;
using FluentValidation;
using LCR_Application.Common.Behaviors;
using LCR_Application.Common.Messaging;
using LCR_Application.Features.Profiles.Rules;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace LCR_Application;

public static class DependencyInjection
{
    private static readonly Assembly ApplicationAssembly = typeof(DependencyInjection).Assembly;

    /// <summary>
    /// Registers every validator and handler in this assembly. Each handler is resolved
    /// wrapped as Logging -> Validation -> Handler, so callers only inject the interface,
    /// for example <c>ICommandHandler&lt;CreateProfile.Command, Guid&gt;</c>.
    /// Infrastructure registers IRepository&lt;&gt;, IUnitOfWork and IFileStorage.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(ApplicationAssembly, ServiceLifetime.Scoped, includeInternalTypes: true);

        // The host binds ProfileRulesOptions to configuration, as it does for the upload limits.
        services.AddSingleton<ProfileRules>();
        services.AddSingleton<IValidateOptions<ProfileRulesOptions>, ProfileRulesOptionsValidator>();

        var handlerTypes = ApplicationAssembly
            .GetTypes()
            // The decorators are open generics, so this filter also keeps them out.
            .Where(t => t is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false });

        foreach (var implementation in handlerTypes)
        {
            foreach (var service in implementation.GetInterfaces().Where(i => i.IsGenericType))
            {
                var decorators = DecoratorsFor(service.GetGenericTypeDefinition());
                if (decorators is null)
                {
                    continue;
                }

                services.AddScoped(implementation);
                services.AddScoped(service, sp => Decorate(sp, implementation, service, decorators));
            }
        }

        return services;
    }

    /// <summary>Decorators from innermost to outermost.</summary>
    private static Type[]? DecoratorsFor(Type handlerDefinition)
    {
        if (handlerDefinition == typeof(ICommandHandler<>))
        {
            return [typeof(ValidationCommandHandlerDecorator<>), typeof(LoggingCommandHandlerDecorator<>)];
        }

        if (handlerDefinition == typeof(ICommandHandler<,>))
        {
            return [typeof(ValidationCommandHandlerDecorator<,>), typeof(LoggingCommandHandlerDecorator<,>)];
        }

        if (handlerDefinition == typeof(IQueryHandler<,>))
        {
            return [typeof(ValidationQueryHandlerDecorator<,>), typeof(LoggingQueryHandlerDecorator<,>)];
        }

        return null;
    }

    private static object Decorate(IServiceProvider sp, Type implementation, Type service, Type[] decorators)
    {
        var handler = sp.GetRequiredService(implementation);
        var typeArguments = service.GetGenericArguments();

        foreach (var decorator in decorators)
        {
            handler = ActivatorUtilities.CreateInstance(sp, decorator.MakeGenericType(typeArguments), handler);
        }

        return handler;
    }
}
