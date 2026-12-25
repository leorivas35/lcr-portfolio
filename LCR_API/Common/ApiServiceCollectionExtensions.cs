using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using LCR_API.Features.Account;
using LCR_API.OpenApi;
using LCR_API.Security;
using LCR_Application.Common.Files;
using LCR_Application.Common.Security;
using LCR_Application.Features.Profiles.Rules;
using LCR_Infrastructure.SecurityManager.Jwt;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace LCR_API.Common;

/// <summary>The API's own registrations, kept out of Program.cs so it reads as a list of steps.</summary>
public static class ApiServiceCollectionExtensions
{
    /// <summary>Controllers, problem details, the current user and the upload limits.</summary>
    public static IServiceCollection AddApiCore(this IServiceCollection services)
    {
        services.AddControllers()
            // "Document"/"Image" instead of 0/1 in JSON, easier to read in the Angular client.
            .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        services.AddProblemDetails();
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();

        // Options pattern: upload limit from the "FileUpload" section, checked at start-up.
        services.AddOptions<FileUploadOptions>()
            .BindConfiguration(FileUploadOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Options pattern: business rules from the "ProfileRules" section, compiled at start-up.
        services.AddOptions<ProfileRulesOptions>()
            .BindConfiguration(ProfileRulesOptions.SectionName)
            .ValidateOnStart();

        // The request body limit for the upload endpoints is raised by [FileUploadLimit];
        // multipart parsing has its own limit, which follows the same setting.
        services.AddOptions<FormOptions>()
            .Configure<IOptions<FileUploadOptions>>((form, upload) =>
                form.MultipartBodyLengthLimit = FileUploadLimitAttribute.BodyLimitFor(upload.Value));

        return services;
    }

    /// <summary>
    /// JWT bearer authentication with the settings from the "Jwt" section, and a fallback
    /// policy so every endpoint needs a token unless it says [AllowAnonymous].
    /// </summary>
    /// <remarks>
    /// To move to Microsoft Entra ID later, replace AddJwtBearer with
    /// Microsoft.Identity.Web's AddMicrosoftIdentityWebApi(configuration.GetSection("AzureAd")).
    /// CurrentUser already reads Entra's "oid" claim.
    /// </remarks>
    public static IServiceCollection AddApiAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearer, jwtOptions) =>
            {
                var jwt = jwtOptions.Value;

                // Keep claim names as they are in the token ("sub", "role") instead of the long WS-* URIs.
                bearer.MapInboundClaims = false;
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = jwt.CreateSigningKey(),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1),
                    NameClaimType = TokenClaims.Subject,
                    RoleClaimType = TokenClaims.Role,
                };
            });

        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build());

        // Slows down password guessing on login and register: AuthRateLimitPermits requests a minute per client IP.
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(AccountController.AuthRateLimitPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions { PermitLimit = AccountController.AuthRateLimitPermits, Window = TimeSpan.FromMinutes(1) }));
        });

        return services;
    }

    /// <summary>The CORS policy for the Angular client, with origins from the "Cors" section.</summary>
    public static IServiceCollection AddApiCors(this IServiceCollection services)
    {
        services.AddOptions<CorsSettings>()
            .BindConfiguration(CorsSettings.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddCors();
        services.AddOptions<CorsOptions>()
            .Configure<IOptions<CorsSettings>>((cors, settings) =>
                cors.AddPolicy(CorsSettings.PolicyName, policy => policy
                    .WithOrigins(settings.Value.AllowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    // Lets Angular read the download's file name and the new resource's URL.
                    .WithExposedHeaders("Content-Disposition", "Location")));

        return services;
    }

    /// <summary>The OpenAPI document (/openapi/v1.json) with the bearer scheme.</summary>
    public static IServiceCollection AddApiOpenApi(this IServiceCollection services)
    {
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
            options.AddOperationTransformer<BearerSecurityRequirementTransformer>();
        });

        return services;
    }
}
