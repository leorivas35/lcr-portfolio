using LCR_Application.Common.Security;

namespace LCR_Application.Common.Files;

/// <summary>Who may read or change a stored file.</summary>
internal static class StoredFileAccess
{
    /// <summary>
    /// True when the current user may read or change a file owned by <paramref name="ownerId"/>.
    /// </summary>
    /// <remarks>
    /// TODO(Leo): review this rule. Decision of 2026-12-14: files are owner-only, so not even
    /// an Admin can read another user's file. Change it here (for example add
    /// <c>|| user.IsInRole(Roles.Admin)</c>, or sharing) and every Archive handler follows.
    /// </remarks>
    public static bool CanAccess(ICurrentUser user, string? ownerId) =>
        user.UserId is { } userId
        && ownerId is not null
        && string.Equals(userId, ownerId, StringComparison.Ordinal);
}
