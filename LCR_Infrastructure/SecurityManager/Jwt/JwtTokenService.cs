using System.Security.Claims;
using LCR_Application.Common.Security;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace LCR_Infrastructure.SecurityManager.Jwt;

/// <summary>
/// Issues HMAC-signed JWTs. The claim names ("sub", "email", "role") are the standard
/// short ones, which keeps the API ready to accept Microsoft Entra ID tokens later.
/// </summary>
/// <param name="options">The Jwt settings.</param>
/// <param name="timeProvider">The clock. Injected so tests can use a fake time.</param>
internal sealed class JwtTokenService(IOptions<JwtOptions> options, TimeProvider timeProvider) : ITokenService
{
    /// <inheritdoc />
    public AccessToken CreateToken(AuthenticatedUser user)
    {
        var settings = options.Value;
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var expires = now.AddMinutes(settings.AccessTokenMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.UserId),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };
        claims.AddRange(user.Roles.Select(role => new Claim(TokenClaims.Role, role)));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = settings.Issuer,
            Audience = settings.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = expires,
            SigningCredentials = new SigningCredentials(settings.CreateSigningKey(), SecurityAlgorithms.HmacSha256),
        };

        return new AccessToken(new JsonWebTokenHandler().CreateToken(descriptor), expires);
    }
}

/// <summary>Claim names this API puts in, and reads from, its tokens.</summary>
public static class TokenClaims
{
    public const string Subject = JwtRegisteredClaimNames.Sub;

    public const string Role = "role";

    /// <summary>Microsoft Entra ID's stable user id, for when Entra tokens are accepted.</summary>
    public const string EntraObjectId = "oid";
}
