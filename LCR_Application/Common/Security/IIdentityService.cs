using LCR_Application.Common.Results;

namespace LCR_Application.Common.Security;

/// <summary>
/// User accounts. Infrastructure implements it with ASP.NET Core Identity; it can be
/// replaced by Microsoft Entra ID later without touching the handlers.
/// </summary>
public interface IIdentityService
{
    /// <summary>Creates the user account and its profile in one transaction.</summary>
    /// <returns>The new ids, a Conflict when the email is taken, or a Validation error for a weak password.</returns>
    Task<Result<RegisteredAccount>> RegisterAsync(
        string email,
        string password,
        string name,
        CancellationToken cancellationToken = default);

    /// <summary>Checks an email and password, counting failures toward lockout.</summary>
    /// <returns>The user, or an Unauthorized error.</returns>
    Task<Result<AuthenticatedUser>> CheckCredentialsAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default);
}

/// <summary>What registration created.</summary>
public sealed record RegisteredAccount(string UserId, Guid ProfileId);

/// <summary>A user whose credentials were just checked.</summary>
public sealed record AuthenticatedUser(string UserId, string Email, IReadOnlyList<string> Roles);
