using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace LCR_Tests.Api;

/// <summary>
/// Starts the real API in memory (no database is touched) to check the pieces that only
/// show up end to end: authentication, CORS, model validation and the OpenAPI document.
/// </summary>
public sealed class ApiPipelineTests : IClassFixture<ApiPipelineTests.Factory>
{
    public sealed class Factory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.UseSetting("ConnectionStrings:DefaultConnection", "Server=unused;Database=unused;");
            builder.UseSetting("Jwt:SigningKey", new string('t', 48));
        }
    }

    private readonly Factory _factory;

    public ApiPipelineTests(Factory factory)
    {
        _factory = factory;
    }

    [Theory]
    [InlineData("/api/archive/0193c1a0-0000-7000-8000-000000000001")]
    [InlineData("/api/account/profiles/0193c1a0-0000-7000-8000-000000000001")]
    [InlineData("/api/account/profiles/0193c1a0-0000-7000-8000-000000000001/address")]
    public async Task Protected_endpoints_need_a_token(string url)
    {
        var response = await _factory.CreateClient().GetAsync(url, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_is_anonymous_and_validates_its_body()
    {
        var response = await _factory.CreateClient().PostAsJsonAsync(
            "/api/account/login",
            new { email = "not-an-email", password = "" },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Contains("Email", body);
        Assert.Contains("Password", body);
    }

    [Fact]
    public async Task Angular_dev_server_is_allowed_by_cors()
    {
        using var request = new HttpRequestMessage(HttpMethod.Options, "/api/archive");
        request.Headers.Add("Origin", "http://localhost:4200");
        request.Headers.Add("Access-Control-Request-Method", "POST");
        request.Headers.Add("Access-Control-Request-Headers", "authorization");

        var response = await _factory.CreateClient().SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal("http://localhost:4200", response.Headers.GetValues("Access-Control-Allow-Origin").Single());
    }

    [Fact]
    public async Task OpenApi_document_lists_the_endpoints_and_the_bearer_scheme()
    {
        var json = await _factory.CreateClient().GetStringAsync("/openapi/v1.json", TestContext.Current.CancellationToken);

        Assert.Contains("/api/archive/{id}", json);
        Assert.Contains("/api/account/login", json);
        Assert.Contains("/api/account/profiles/{id}/address", json);
        Assert.Contains("\"bearer\"", json);
    }
}
