using LCR_Application.Common.Results;

namespace LCR_Application.Common.Security;

/// <summary>Errors shared by handlers that need a signed-in user.</summary>
public static class SecurityErrors
{
    public static readonly Error NotSignedIn =
        Error.Unauthorized("Auth.NotSignedIn", "You must be signed in.");

    public static readonly Error InvalidCredentials =
        Error.Unauthorized("Auth.InvalidCredentials", "The email or password is incorrect.");

    public static readonly Error LockedOut =
        Error.Unauthorized("Auth.LockedOut", "Too many failed sign-in attempts. Try again later.");
}
