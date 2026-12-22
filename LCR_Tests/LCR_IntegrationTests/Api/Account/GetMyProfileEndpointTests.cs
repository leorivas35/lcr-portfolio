using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using LCR_Application.Features.Profiles;
using LCR_Application.Features.Profiles.Queries;

namespace LCR_IntegrationTests.Api.Account;

/// <summary>GET api/account/profiles/me</summary>
public sealed class GetMyProfileEndpointTests : IAsyncDisposable
{
    private const string Url = "/api/account/profiles/me";
    private const string Owner = "user-1";

    private readonly ApiFactory _factory = new();
    private readonly IProfileReadService _profiles;
    private readonly Guid _profileId = Guid.NewGuid();

    public GetMyProfileEndpointTests()
    {
        _profiles = _factory.Fake<IProfileReadService>();
        _profiles.GetIdByOwnerAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns((Guid?)null);
        _profiles.GetIdByOwnerAsync(Owner, Arg.Any<CancellationToken>()).Returns(_profileId);
        _profiles.GetByIdAsync(_profileId, Arg.Any<CancellationToken>())
            .Returns(new GetProfileSingle.ProfileDto(_profileId, "Leo", "Engineer", 2, 1, DateTime.UtcNow, null));
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public ValueTask DisposeAsync() => _factory.DisposeAsync();

    [Fact]
    public async Task The_signed_in_user_gets_their_own_profile()
    {
        var response = await _factory.CreateClientAs(Owner).GetAsync(Url, Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(Ct);
        Assert.Equal(_profileId, body.GetProperty("id").GetGuid());
        Assert.Equal("Leo", body.GetProperty("name").GetString());
    }

    [Fact]
    public async Task A_user_without_a_profile_gets_404()
    {
        var response = await _factory.CreateClientAs("user-2").GetAsync(Url, Ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Without_a_token_it_answers_401()
    {
        var response = await _factory.CreateClient().GetAsync(Url, Ct);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        await _profiles.DidNotReceiveWithAnyArgs().GetIdByOwnerAsync(default!, Ct);
    }
}
