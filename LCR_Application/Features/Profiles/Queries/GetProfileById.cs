using FluentValidation;
using LCR_Application.Common.Messaging;
using LCR_Application.Common.Results;
using LCR_Application.Common.Security;

namespace LCR_Application.Features.Profiles.Queries;

/// <summary>Reads one profile for its owner or an admin. Same answer as <see cref="GetProfileSingle"/>, plus the access check.</summary>
public static class GetProfileById
{
    public sealed record Query(Guid Id) : IQuery<GetProfileSingle.ProfileDto>;

    internal sealed class Validator : AbstractValidator<Query>
    {
        public Validator()
        {
            RuleFor(q => q.Id).NotEmpty();
        }
    }

    internal sealed class Handler(IProfileReadService profiles, ICurrentUser currentUser)
        : IQueryHandler<Query, GetProfileSingle.ProfileDto>
    {
        public async Task<Result<GetProfileSingle.ProfileDto>> HandleAsync(Query query, CancellationToken cancellationToken = default)
        {
            var access = await ProfileAccess.CheckReadAsync(profiles, currentUser, query.Id, cancellationToken);
            if (access.IsFailure)
            {
                return access.Error;
            }

            var profile = await profiles.GetByIdAsync(query.Id, cancellationToken);

            return profile is null
                ? Error.NotFound("Profile.NotFound", $"Profile '{query.Id}' was not found.")
                : profile;
        }
    }
}
