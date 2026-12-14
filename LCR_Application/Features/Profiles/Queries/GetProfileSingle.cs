using FluentValidation;
using LCR_Application.Common.Messaging;
using LCR_Application.Common.Results;

namespace LCR_Application.Features.Profiles.Queries;

/// <summary>Reads one profile by id.</summary>
public static class GetProfileSingle
{
    /// <summary>The request: the id of the profile to read.</summary>
    public sealed record Query(Guid Id) : IQuery<ProfileDto>;

    /// <summary>The profile details returned to the caller, with counts instead of the full file lists.</summary>
    public sealed record ProfileDto(
        Guid Id,
        string? Name,
        string? Description,
        int DocumentCount,
        int ImageCount,
        DateTime CreatedAtUtc,
        DateTime? UpdatedAtUtc);

    /// <summary>Rejects an empty id before any database work happens.</summary>
    internal sealed class Validator : AbstractValidator<Query>
    {
        /// <summary>Declares the rule: the id must not be <see cref="Guid.Empty"/>.</summary>
        public Validator()
        {
            RuleFor(q => q.Id)
                .NotEmpty();
        }
    }

    /// <summary>
    /// Runs the query. The reading itself is delegated to <see cref="IProfileReadService"/>;
    /// this handler turns "not found" into an <see cref="Error"/> so the API can answer 404.
    /// </summary>
    /// <param name="profiles">The read service, injected by the DI container.</param>
    internal sealed class Handler(IProfileReadService profiles) : IQueryHandler<Query, ProfileDto>
    {
        /// <summary>Reads the profile with the requested id.</summary>
        /// <param name="query">Holds the id of the profile to read.</param>
        /// <param name="cancellationToken">Cancels the database query.</param>
        /// <returns>The profile, or a NotFound error when no profile has that id.</returns>
        public async Task<Result<ProfileDto>> HandleAsync(Query query, CancellationToken cancellationToken = default)
        {
            var profile = await profiles.GetByIdAsync(query.Id, cancellationToken);

            return profile is null
                ? Error.NotFound("Profile.NotFound", $"Profile '{query.Id}' was not found.")
                : profile;
        }
    }
}
