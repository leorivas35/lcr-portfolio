using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using LCR_API.Features.Account;
using LCR_Application.Common.Results;
using LCR_Application.Common.Security;

namespace LCR_IntegrationTests.Api.Account;

/// <summary>POST api/account/register</summary>
public sealed class RegisterEndpointTests : IAsyncDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly IIdentityService _identity;
    private readonly Guid _profileId = Guid.NewGuid();

    public RegisterEndpointTests()
    {
        _identity = _factory.Fake<IIdentityService>();
        _identity.RegisterAsync("leo@example.com", "Passw0rd!", "Leo", Arg.Any<CancellationToken>())
            .Returns(Result.Success(new RegisteredAccount("user-1", _profileId)));
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public ValueTask DisposeAsync() => _factory.DisposeAsync();

    [Fact]
    public async Task Creates_the_account_and_answers_201_pointing_at_the_profile()
    {
        var response = await _factory.CreateClient().PostAsJsonAsync(
            "/api/account/register",
            new { email = "leo@example.com", password = "Passw0rd!", name = "Leo" },
            Ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal($"/api/account/profiles/{_profileId}", response.Headers.Location!.AbsolutePath);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(Ct);
        Assert.Equal("user-1", body.GetProperty("userId").GetString());
        Assert.Equal(_profileId, body.GetProperty("profileId").GetGuid());
    }

    [Fact]
    public async Task A_taken_email_answers_409()
    {
        _identity.RegisterAsync("taken@example.com", Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<RegisteredAccount>(Error.Conflict("Account.EmailTaken", "An account with this email already exists.")));

        var response = await _factory.CreateClient().PostAsJsonAsync(
            "/api/account/register",
            new { email = "taken@example.com", password = "Passw0rd!", name = "Leo" },
            Ct);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Contains("Account.EmailTaken", await response.Content.ReadAsStringAsync(Ct));
    }

    [Theory]
    [InlineData("not-an-email", "Passw0rd!", "Leo", "Email")]
    [InlineData("leo@example.com", "short", "Leo", "Password")]
    [InlineData("leo@example.com", "Passw0rd!", "", "Name")]
    public async Task Invalid_fields_answer_400_naming_the_field(string email, string password, string name, string field)
    {
        var response = await _factory.CreateClient().PostAsJsonAsync("/api/account/register", new { email, password, name }, Ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(field, await response.Content.ReadAsStringAsync(Ct));
        await _identity.DidNotReceiveWithAnyArgs().RegisterAsync(default!, default!, default!, Ct);
    }

    [Fact]
    public async Task Attempts_over_the_limit_answer_429_without_reaching_the_handler()
    {
        var client = _factory.CreateClient();
        // Same values as the constructor's stub, so every permitted attempt answers 201.
        var request = new { email = "leo@example.com", password = "Passw0rd!", name = "Leo" };

        for (var i = 0; i < AccountController.AuthRateLimitPermits; i++)
        {
            var allowed = await client.PostAsJsonAsync("/api/account/register", request, Ct);
            Assert.Equal(HttpStatusCode.Created, allowed.StatusCode);
        }

        var rejected = await client.PostAsJsonAsync("/api/account/register", request, Ct);

        Assert.Equal(HttpStatusCode.TooManyRequests, rejected.StatusCode);
        await _identity.ReceivedWithAnyArgs(AccountController.AuthRateLimitPermits)
            .RegisterAsync(default!, default!, default!, Ct);
    }
}
