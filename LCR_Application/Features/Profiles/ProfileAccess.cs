using LCR_Application.Common.Results;
using LCR_Application.Common.Security;

namespace LCR_Application.Features.Profiles;

/// <summary>Who may read a profile and its address: the user who owns it, and admins.</summary>
internal static class ProfileAccess
{
    /// <summary>
    /// Checks the current user against the profile's owner. Another user's profile answers
    /// NotFound rather than Forbidden, so profile ids cannot be probed.
    /// </summary>
    /// <returns>The profile's owner when access is allowed, or the error to return.</returns>
    public static async Task<Result<ProfileOwner>> CheckReadAsync(
        IProfileReadService profiles,
        ICurrentUser currentUser,
        Guid profileId,
        CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId)
        {
            return SecurityErrors.NotSignedIn;
        }

        var owner = await profiles.GetOwnerAsync(profileId, cancellationToken);
        var allowed = owner is not null
            && (string.Equals(owner.OwnerId, userId, StringComparison.Ordinal) || currentUser.IsInRole(Roles.Admin));

        return allowed
            ? owner!
            : Error.NotFound("Profile.NotFound", $"Profile '{profileId}' was not found.");
    }
}
