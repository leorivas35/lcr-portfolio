using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using LCR_API.Features.Account;
using LCR_Application.Common.Results;
using LCR_Application.Common.Security;
using LCR_Application.Features.Profiles;

namespace LCR_IntegrationTests.Api.Account;

/// <summary>POST api/account/login</summary>
public sealed class LoginEndpointTests : IAsyncDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly IIdentityService _identity;

    public LoginEndpointTests()
    {
        _identity = _factory.Fake<IIdentityService>();
        // No database: a profile lookup finds nothing, which is enough to prove the token was accepted.
        _factory.Fake<IProfileReadService>();
        _identity.CheckCredentialsAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<AuthenticatedUser>(SecurityErrors.InvalidCredentials));
        _identity.CheckCredentialsAsync("leo@example.com", "Passw0rd!", Arg.Any<CancellationToken>())
            .Returns(Result.Success(new AuthenticatedUser("user-1", "leo@example.com", [])));
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public ValueTask DisposeAsync() => _factory.DisposeAsync();

    [Fact]
    public async Task Valid_credentials_return_a_bearer_token_that_the_api_accepts()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/account/login", new { email = "leo@example.com", password = "Passw0rd!" }, Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(Ct);
        Assert.Equal("Bearer", body.GetProperty("tokenType").GetString());
        Assert.Equal("user-1", body.GetProperty("userId").GetString());

        // The token works on a protected endpoint: authentication passes and the handler answers 404.
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body.GetProperty("accessToken").GetString());
        var protectedResponse = await client.GetAsync($"/api/account/profiles/{Guid.NewGuid()}", Ct);
        Assert.Equal(HttpStatusCode.NotFound, protectedResponse.StatusCode);
    }

    [Fact]
    public async Task Wrong_credentials_answer_401_with_a_problem()
    {
        var response = await _factory.CreateClient().PostAsJsonAsync("/api/account/login", new { email = "leo@example.com", password = "wrong" }, Ct);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Contains("Auth.InvalidCredentials", await response.Content.ReadAsStringAsync(Ct));
    }

    [Fact]
    public async Task A_malformed_body_answers_400_without_checking_credentials()
    {
        var response = await _factory.CreateClient().PostAsJsonAsync("/api/account/login", new { email = "not-an-email", password = "" }, Ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync(Ct);
        Assert.Contains("Email", body);
        Assert.Contains("Password", body);
        await _identity.DidNotReceiveWithAnyArgs().CheckCredentialsAsync(default!, default!, Ct);
    }

    [Fact]
    public async Task Attempts_over_the_limit_answer_429_without_checking_credentials()
    {
        var client = _factory.CreateClient();
        var request = new { email = "leo@example.com", password = "wrong" };

        for (var i = 0; i < AccountController.AuthRateLimitPermits; i++)
        {
            var allowed = await client.PostAsJsonAsync("/api/account/login", request, Ct);
            Assert.Equal(HttpStatusCode.Unauthorized, allowed.StatusCode);
        }

        var rejected = await client.PostAsJsonAsync("/api/account/login", request, Ct);

        Assert.Equal(HttpStatusCode.TooManyRequests, rejected.StatusCode);
        await _identity.ReceivedWithAnyArgs(AccountController.AuthRateLimitPermits)
            .CheckCredentialsAsync(default!, default!, Ct);
    }
}
