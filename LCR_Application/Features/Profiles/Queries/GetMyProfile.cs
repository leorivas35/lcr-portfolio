using LCR_Application.Common.Messaging;
using LCR_Application.Common.Results;
using LCR_Application.Common.Security;

namespace LCR_Application.Features.Profiles.Queries;

/// <summary>Reads the signed-in user's own profile, for clients that do not know its id (login does not return it).</summary>
public static class GetMyProfile
{
    public sealed record Query : IQuery<GetProfileSingle.ProfileDto>;

    internal sealed class Handler(IProfileReadService profiles, ICurrentUser currentUser)
        : IQueryHandler<Query, GetProfileSingle.ProfileDto>
    {
        public async Task<Result<GetProfileSingle.ProfileDto>> HandleAsync(Query query, CancellationToken cancellationToken = default)
        {
            if (currentUser.UserId is not { } userId)
            {
                return SecurityErrors.NotSignedIn;
            }

            var profile = await profiles.GetIdByOwnerAsync(userId, cancellationToken) is { } profileId
                ? await profiles.GetByIdAsync(profileId, cancellationToken)
                : null;

            return profile is null
                ? Error.NotFound("Profile.NotFound", "You do not have a profile.")
                : profile;
        }
    }
}
