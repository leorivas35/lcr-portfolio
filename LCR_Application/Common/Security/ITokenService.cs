namespace LCR_Application.Common.Security;

/// <summary>Issues access tokens (JWTs) for a signed-in user.</summary>
public interface ITokenService
{
    AccessToken CreateToken(AuthenticatedUser user);
}

/// <summary>A signed access token and when it stops being accepted.</summary>
public sealed record AccessToken(string Token, DateTime ExpiresAtUtc);
