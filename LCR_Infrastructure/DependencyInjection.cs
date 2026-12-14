using LCR_Application.Common.Persistence;
using LCR_Application.Common.Storage;
using LCR_Application.Features.Profiles;
using LCR_Infrastructure.Data;
using LCR_Infrastructure.Data.Interceptors;
using LCR_Infrastructure.Data.Repositories;
using LCR_Infrastructure.SecurityManager.AspNetIdentity;
using LCR_Infrastructure.Services.Profiles;
using LCR_Infrastructure.Services.Storage;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LCR_Infrastructure;

/// <summary>
/// Extension methods that plug Infrastructure into the API's service container.
/// Keeping registrations here means the API does not need to know any concrete class.
/// </summary>
public static class DependencyInjection
{
    /// <summary>Name of the connection string under "ConnectionStrings" in appsettings.</summary>
    public const string ConnectionStringName = "DefaultConnection";

    /// <summary>
    /// Registers the implementations of the interfaces Application declares:
    /// the DbContext, IRepository&lt;&gt;, IUnitOfWork, the read services, IFileStorage
    /// and ASP.NET Core Identity. Call it from the API after <c>AddApplication()</c>.
    /// </summary>
    /// <param name="services">The API's service collection.</param>
    /// <param name="configuration">The API's configuration (appsettings, environment variables, user secrets).</param>
    /// <returns>The same collection, so calls can be chained.</returns>
    /// <exception cref="InvalidOperationException">The connection string is missing.</exception>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException($"Connection string '{ConnectionStringName}' is not configured.");

        services.AddSingleton(TimeProvider.System);
        services.AddScoped<AuditTimestampsInterceptor>();

        // Scoped: one ApplicationContext per HTTP request, shared by every repository in it.
        services.AddDbContext<ApplicationContext>((sp, options) =>
        {
            options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure());
            options.AddInterceptors(sp.GetRequiredService<AuditTimestampsInterceptor>());
        });

        services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IProfileReadService, ProfileReadService>();

        services.Configure<LocalFileStorageOptions>(configuration.GetSection(LocalFileStorageOptions.SectionName));
        services.AddSingleton<IFileStorage, LocalFileStorage>();

        services.AddIdentityCore<AppUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationContext>();

        return services;
    }
}
