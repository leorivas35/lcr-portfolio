using System.Net.Http.Headers;
using LCR_Application.Common.Security;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace LCR_IntegrationTests.Api;

/// <summary>
/// Runs the real API in memory: routing, model binding, JWT validation, the fallback
/// authorization policy, the real handlers with their validation and access checks, and
/// the real error mapping. Only the data boundary (stores, read service, identity store,
/// unit of work) is replaced, so no SQL Server is needed.
/// </summary>
/// <remarks>Create one per test: replacements are fixed when the host starts.</remarks>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly Dictionary<Type, object> _replacements = [];

    /// <summary>Replaces <typeparamref name="T"/> in DI with an NSubstitute fake. Call before the first request.</summary>
    public T Fake<T>()
        where T : class
    {
        var fake = Substitute.For<T>();
        _replacements[typeof(T)] = fake;
        return fake;
    }

    /// <summary>A client that sends a real access token, signed by the API's own token service.</summary>
    public HttpClient CreateClientAs(string userId, params string[] roles)
    {
        var client = CreateClient();
        var token = Services.GetRequiredService<ITokenService>()
            .CreateToken(new AuthenticatedUser(userId, $"{userId}@example.com", roles));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.Token);
        return client;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:DefaultConnection", "Server=unused;Database=unused;");
        builder.UseSetting("Jwt:SigningKey", new string('t', 48));

        builder.ConfigureTestServices(services =>
        {
            foreach (var (type, fake) in _replacements)
            {
                services.RemoveAll(type);
                services.AddScoped(type, _ => fake);
            }
        });
    }
}
