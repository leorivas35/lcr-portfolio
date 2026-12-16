namespace LCR_IntegrationTests.Api;

/// <summary>Cross-cutting checks that belong to no single endpoint: CORS and the OpenAPI document.</summary>
public sealed class ApiPipelineTests : IAsyncDisposable
{
    private readonly ApiFactory _factory = new();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public ValueTask DisposeAsync() => _factory.DisposeAsync();

    [Fact]
    public async Task Angular_dev_server_is_allowed_by_cors()
    {
        using var request = new HttpRequestMessage(HttpMethod.Options, "/api/archive");
        request.Headers.Add("Origin", "http://localhost:4200");
        request.Headers.Add("Access-Control-Request-Method", "POST");
        request.Headers.Add("Access-Control-Request-Headers", "authorization");

        var response = await _factory.CreateClient().SendAsync(request, Ct);

        Assert.Equal("http://localhost:4200", response.Headers.GetValues("Access-Control-Allow-Origin").Single());
    }

    [Fact]
    public async Task Other_origins_are_not_allowed_by_cors()
    {
        using var request = new HttpRequestMessage(HttpMethod.Options, "/api/archive");
        request.Headers.Add("Origin", "https://evil.example");
        request.Headers.Add("Access-Control-Request-Method", "POST");

        var response = await _factory.CreateClient().SendAsync(request, Ct);

        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Fact]
    public async Task OpenApi_document_lists_every_endpoint_and_the_bearer_scheme()
    {
        var json = await _factory.CreateClient().GetStringAsync("/openapi/v1.json", Ct);

        Assert.Contains("/api/archive", json);
        Assert.Contains("/api/archive/{id}", json);
        Assert.Contains("/api/account/login", json);
        Assert.Contains("/api/account/register", json);
        Assert.Contains("/api/account/profiles/{id}", json);
        Assert.Contains("/api/account/profiles/{id}/address", json);
        Assert.Contains("\"bearer\"", json);
    }
}
