namespace LCR_Application.Common.Security;

/// <summary>
/// The user who sent the current request. The API implements it from the validated
/// access token, so handlers never touch HttpContext.
/// </summary>
public interface ICurrentUser
{
    /// <summary>The user's id (the token's "sub" claim, or "oid" for Microsoft Entra ID), or null when nobody is signed in.</summary>
    string? UserId { get; }

    /// <summary>True when the request carries a valid access token.</summary>
    bool IsAuthenticated { get; }

    /// <summary>True when the token carries the role, for example <see cref="Roles.Admin"/>.</summary>
    bool IsInRole(string role);
}
