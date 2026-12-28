using System.Reflection;
using FluentValidation;
using LCR_Application.Common.Behaviors;
using LCR_Application.Features.Profiles.Rules;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace LCR_Application;

public static class DependencyInjection
{
    private static readonly Assembly ApplicationAssembly = typeof(DependencyInjection).Assembly;

    /// <summary>
    /// Registers every validator and MediatR handler in this assembly. Each request runs as
    /// Logging -> Validation -> Handler, so callers only inject <see cref="MediatR.ISender"/>.
    /// Infrastructure registers IRepository&lt;&gt;, IUnitOfWork and IFileStorage.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(ApplicationAssembly, ServiceLifetime.Scoped, includeInternalTypes: true);

        // The host binds ProfileRulesOptions to configuration, as it does for the upload limits.
        services.AddSingleton<ProfileRules>();
        services.AddSingleton<IValidateOptions<ProfileRulesOptions>, ProfileRulesOptionsValidator>();

        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(ApplicationAssembly);

            // Behaviors run in this order: the first one added is the outermost.
            configuration.AddOpenBehavior(typeof(LoggingBehavior<,>));
            configuration.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        return services;
    }
}
