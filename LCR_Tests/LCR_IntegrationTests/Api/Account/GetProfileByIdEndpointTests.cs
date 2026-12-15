using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using LCR_Application.Features.Profiles;
using LCR_Application.Features.Profiles.Queries;

namespace LCR_IntegrationTests.Api.Account;

/// <summary>GET api/account/profiles/{id}</summary>
public sealed class GetProfileByIdEndpointTests : IAsyncDisposable
{
    private const string Owner = "user-1";

    private readonly ApiFactory _factory = new();
    private readonly IProfileReadService _profiles;
    private readonly Guid _profileId = Guid.NewGuid();

    public GetProfileByIdEndpointTests()
    {
        _profiles = _factory.Fake<IProfileReadService>();
        _profiles.GetOwnerAsync(_profileId, Arg.Any<CancellationToken>()).Returns(new ProfileOwner(_profileId, Owner));
        _profiles.GetByIdAsync(_profileId, Arg.Any<CancellationToken>())
            .Returns(new GetProfileSingle.ProfileDto(_profileId, "Leo", "Engineer", 2, 1, DateTime.UtcNow, null));
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public ValueTask DisposeAsync() => _factory.DisposeAsync();

    [Theory]
    [InlineData(Owner, new string[0])]
    [InlineData("admin-1", new[] { "Admin" })]
    public async Task Owner_and_admins_get_200(string userId, string[] roles)
    {
        var response = await _factory.CreateClientAs(userId, roles).GetAsync($"/api/account/profiles/{_profileId}", Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(Ct);
        Assert.Equal("Leo", body.GetProperty("name").GetString());
        Assert.Equal(2, body.GetProperty("documentCount").GetInt32());
    }

    [Fact]
    public async Task Another_user_gets_404()
    {
        var response = await _factory.CreateClientAs("user-2").GetAsync($"/api/account/profiles/{_profileId}", Ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        await _profiles.DidNotReceiveWithAnyArgs().GetByIdAsync(default, Ct);
    }

    [Fact]
    public async Task An_unknown_profile_gets_404()
    {
        var response = await _factory.CreateClientAs(Owner).GetAsync($"/api/account/profiles/{Guid.NewGuid()}", Ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Without_a_token_it_answers_401()
    {
        var response = await _factory.CreateClient().GetAsync($"/api/account/profiles/{_profileId}", Ct);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
