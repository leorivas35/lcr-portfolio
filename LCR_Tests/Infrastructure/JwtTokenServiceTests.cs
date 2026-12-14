using LCR_Application.Common.Security;
using LCR_Infrastructure.SecurityManager.Jwt;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace LCR_Tests.Infrastructure;

public sealed class JwtTokenServiceTests
{
    private static readonly JwtOptions Settings = new()
    {
        Issuer = "lcr-tests",
        Audience = "lcr-angular",
        SigningKey = new string('k', 48),
        AccessTokenMinutes = 30,
    };

    [Fact]
    public async Task Token_carries_the_user_and_roles_and_validates_with_the_same_settings()
    {
        var now = new DateTimeOffset(2026, 12, 14, 12, 0, 0, TimeSpan.Zero);
        var service = new JwtTokenService(Options.Create(Settings), new FakeTimeProvider(now));

        var token = service.CreateToken(new AuthenticatedUser("user-1", "leo@example.com", [Roles.Admin]));

        Assert.Equal(now.UtcDateTime.AddMinutes(30), token.ExpiresAtUtc);

        var validation = await new JsonWebTokenHandler().ValidateTokenAsync(token.Token, new TokenValidationParameters
        {
            ValidIssuer = Settings.Issuer,
            ValidAudience = Settings.Audience,
            IssuerSigningKey = Settings.CreateSigningKey(),
            // The fake clock is in the past relative to the real one used by the validator.
            ValidateLifetime = false,
        });

        Assert.True(validation.IsValid, validation.Exception?.Message);
        Assert.Equal("user-1", validation.Claims[TokenClaims.Subject]);
        Assert.Equal("leo@example.com", validation.Claims[JwtRegisteredClaimNames.Email]);
        Assert.Equal(Roles.Admin, validation.Claims[TokenClaims.Role]);
    }

    [Fact]
    public async Task Token_signed_with_another_key_is_rejected()
    {
        var service = new JwtTokenService(Options.Create(Settings), TimeProvider.System);
        var token = service.CreateToken(new AuthenticatedUser("user-1", "leo@example.com", []));

        var validation = await new JsonWebTokenHandler().ValidateTokenAsync(token.Token, new TokenValidationParameters
        {
            ValidIssuer = Settings.Issuer,
            ValidAudience = Settings.Audience,
            IssuerSigningKey = new JwtOptions { SigningKey = new string('x', 48) }.CreateSigningKey(),
        });

        Assert.False(validation.IsValid);
    }
}
