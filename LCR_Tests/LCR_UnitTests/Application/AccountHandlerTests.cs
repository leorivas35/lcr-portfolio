﻿using LCR_Application.Common.Results;
using LCR_Application.Common.Security;
using LCR_Application.Features.Profiles;
using LCR_Application.Features.Profiles.Commands;
using LCR_Application.Features.Profiles.Queries;

namespace LCR_UnitTests.Application;

public sealed class AccountHandlerTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private const string Owner = "user-1";

    private readonly IProfileReadService _profiles = Substitute.For<IProfileReadService>();
    private readonly Guid _profileId = Guid.NewGuid();

    public AccountHandlerTests()
    {
        _profiles.GetOwnerAsync(_profileId, Arg.Any<CancellationToken>()).Returns(new ProfileOwner(_profileId, Owner));
        _profiles.GetByIdAsync(_profileId, Arg.Any<CancellationToken>())
            .Returns(new GetProfileSingle.ProfileDto(_profileId, "Leo", null, 0, 0, DateTime.UtcNow, null));
    }

    [Theory]
    [InlineData(Owner, new string[0])]
    [InlineData("admin-1", new[] { Roles.Admin })]
    public async Task Profile_can_be_read_by_its_owner_and_by_admins(string userId, string[] roles)
    {
        var handler = new GetProfileById.Handler(_profiles, new FakeCurrentUser(userId, roles));

        var result = await handler.HandleAsync(new GetProfileById.Query(_profileId), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal("Leo", result.Value.Name);
    }

    [Fact]
    public async Task Profile_of_another_user_is_not_found()
    {
        var handler = new GetProfileById.Handler(_profiles, new FakeCurrentUser("user-2"));

        var result = await handler.HandleAsync(new GetProfileById.Query(_profileId), Ct);

        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        await _profiles.DidNotReceiveWithAnyArgs().GetByIdAsync(default, Ct);
    }

    [Fact]
    public async Task Profile_needs_a_signed_in_user()
    {
        var handler = new GetProfileById.Handler(_profiles, FakeCurrentUser.Anonymous);

        var result = await handler.HandleAsync(new GetProfileById.Query(_profileId), Ct);

        Assert.Equal(ErrorType.Unauthorized, result.Error.Type);
    }

    [Fact]
    public async Task My_profile_is_found_by_the_signed_in_user()
    {
        _profiles.GetIdByOwnerAsync(Owner, Arg.Any<CancellationToken>()).Returns(_profileId);
        var handler = new GetMyProfile.Handler(_profiles, new FakeCurrentUser(Owner));

        var result = await handler.HandleAsync(new GetMyProfile.Query(), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal(_profileId, result.Value.Id);
    }

    [Fact]
    public async Task My_profile_is_not_found_when_the_user_has_none()
    {
        _profiles.GetIdByOwnerAsync("user-2", Arg.Any<CancellationToken>()).Returns((Guid?)null);
        var handler = new GetMyProfile.Handler(_profiles, new FakeCurrentUser("user-2"));

        var result = await handler.HandleAsync(new GetMyProfile.Query(), Ct);

        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        await _profiles.DidNotReceiveWithAnyArgs().GetByIdAsync(default, Ct);
    }

    [Fact]
    public async Task My_profile_needs_a_signed_in_user()
    {
        var handler = new GetMyProfile.Handler(_profiles, FakeCurrentUser.Anonymous);

        var result = await handler.HandleAsync(new GetMyProfile.Query(), Ct);

        Assert.Equal(ErrorType.Unauthorized, result.Error.Type);
        await _profiles.DidNotReceiveWithAnyArgs().GetIdByOwnerAsync(default!, Ct);
    }

    [Fact]
    public async Task Address_is_read_from_the_owners_account()
    {
        var address = new GetProfileAddress.AddressDto("1 Main St", "Miami", "FL", "33101", "USA");
        _profiles.GetOwnerAddressAsync(Owner, Arg.Any<CancellationToken>()).Returns(address);
        var handler = new GetProfileAddress.Handler(_profiles, new FakeCurrentUser(Owner));

        var result = await handler.HandleAsync(new GetProfileAddress.Query(_profileId), Ct);

        Assert.Equal(address, result.Value);
    }

    [Fact]
    public async Task Missing_address_is_not_found()
    {
        var handler = new GetProfileAddress.Handler(_profiles, new FakeCurrentUser(Owner));

        var result = await handler.HandleAsync(new GetProfileAddress.Query(_profileId), Ct);

        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        Assert.Equal("Address.NotFound", result.Error.Code);
    }

    [Fact]
    public async Task Address_of_another_user_is_not_found_even_when_it_exists()
    {
        var handler = new GetProfileAddress.Handler(_profiles, new FakeCurrentUser("user-2"));

        var result = await handler.HandleAsync(new GetProfileAddress.Query(_profileId), Ct);

        Assert.Equal("Profile.NotFound", result.Error.Code);
        await _profiles.DidNotReceiveWithAnyArgs().GetOwnerAddressAsync(default!, Ct);
    }

    [Fact]
    public async Task Login_with_wrong_credentials_is_unauthorized_and_issues_no_token()
    {
        var identity = Substitute.For<IIdentityService>();
        var tokens = Substitute.For<ITokenService>();
        identity.CheckCredentialsAsync("leo@example.com", "wrong", Arg.Any<CancellationToken>())
            .Returns(Result.Failure<AuthenticatedUser>(SecurityErrors.InvalidCredentials));

        var result = await new Login.Handler(identity, tokens).HandleAsync(new Login.Command(" leo@example.com ", "wrong"), Ct);

        Assert.Equal(ErrorType.Unauthorized, result.Error.Type);
        tokens.DidNotReceiveWithAnyArgs().CreateToken(default!);
    }

    [Fact]
    public async Task Login_returns_a_bearer_token()
    {
        var identity = Substitute.For<IIdentityService>();
        var tokens = Substitute.For<ITokenService>();
        var user = new AuthenticatedUser(Owner, "leo@example.com", [Roles.Admin]);
        var expires = DateTime.UtcNow.AddHours(1);
        identity.CheckCredentialsAsync("leo@example.com", "Passw0rd!", Arg.Any<CancellationToken>()).Returns(Result.Success(user));
        tokens.CreateToken(user).Returns(new AccessToken("jwt", expires));

        var result = await new Login.Handler(identity, tokens).HandleAsync(new Login.Command("leo@example.com", "Passw0rd!"), Ct);

        Assert.Equal(new[] { "jwt", "Bearer", Owner }, new[] { result.Value.AccessToken, result.Value.TokenType, result.Value.UserId });
        Assert.Equal(expires, result.Value.ExpiresAtUtc);
    }

    [Fact]
    public async Task Register_returns_the_new_ids()
    {
        var identity = Substitute.For<IIdentityService>();
        identity.RegisterAsync("leo@example.com", "Passw0rd!", "Leo", Arg.Any<CancellationToken>())
            .Returns(Result.Success(new RegisteredAccount(Owner, _profileId)));

        var result = await new Register.Handler(identity).HandleAsync(new Register.Command(" leo@example.com", "Passw0rd!", " Leo "), Ct);

        Assert.Equal(new Register.Response(Owner, _profileId, "leo@example.com"), result.Value);
    }
}
