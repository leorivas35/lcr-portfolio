using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using LCR_Application.Features.Profiles;
using LCR_Application.Features.Profiles.Queries;

namespace LCR_IntegrationTests.Api.Account;

/// <summary>GET api/account/profiles/{id}/address</summary>
public sealed class GetAddressByProfileIdEndpointTests : IAsyncDisposable
{
    private const string Owner = "user-1";

    private readonly ApiFactory _factory = new();
    private readonly IProfileReadService _profiles;
    private readonly Guid _profileId = Guid.NewGuid();

    public GetAddressByProfileIdEndpointTests()
    {
        _profiles = _factory.Fake<IProfileReadService>();
        _profiles.GetOwnerAsync(_profileId, Arg.Any<CancellationToken>()).Returns(new ProfileOwner(_profileId, Owner));
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public ValueTask DisposeAsync() => _factory.DisposeAsync();

    private void GivenAddress() =>
        _profiles.GetOwnerAddressAsync(Owner, Arg.Any<CancellationToken>())
            .Returns(new GetProfileAddress.AddressDto("1 Main St", "Miami", "FL", "33101", "USA"));

    [Theory]
    [InlineData(Owner, new string[0])]
    [InlineData("admin-1", new[] { "Admin" })]
    public async Task Owner_and_admins_get_200_with_the_address(string userId, string[] roles)
    {
        GivenAddress();

        var response = await _factory.CreateClientAs(userId, roles).GetAsync($"/api/account/profiles/{_profileId}/address", Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(Ct);
        Assert.Equal("Miami", body.GetProperty("city").GetString());
        Assert.Equal("USA", body.GetProperty("country").GetString());
    }

    [Fact]
    public async Task Another_user_gets_404_and_the_address_is_never_read()
    {
        GivenAddress();

        var response = await _factory.CreateClientAs("user-2").GetAsync($"/api/account/profiles/{_profileId}/address", Ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        await _profiles.DidNotReceiveWithAnyArgs().GetOwnerAddressAsync(default!, Ct);
    }

    [Fact]
    public async Task A_profile_without_an_address_gets_404()
    {
        var response = await _factory.CreateClientAs(Owner).GetAsync($"/api/account/profiles/{_profileId}/address", Ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("Address.NotFound", await response.Content.ReadAsStringAsync(Ct));
    }

    [Fact]
    public async Task Without_a_token_it_answers_401()
    {
        var response = await _factory.CreateClient().GetAsync($"/api/account/profiles/{_profileId}/address", Ct);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
