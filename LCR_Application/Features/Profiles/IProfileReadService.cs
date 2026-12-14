using LCR_Application.Common.Results;
using LCR_Application.Features.Profiles.Queries;

namespace LCR_Application.Features.Profiles;

/// <summary>
/// Read side of profiles. Infrastructure implements it with no-tracking EF Core
/// queries projected straight to DTOs. The query handlers call it, so validation
/// and logging still run around every read.
/// </summary>
/// <remarks>
/// This is the Dependency Inversion Principle at work: Application (the inner layer)
/// declares what it needs as an interface, and Infrastructure (the outer layer)
/// supplies the implementation. Application never references Infrastructure.
/// </remarks>
public interface IProfileReadService
{
    /// <summary>Reads one page of profiles, ordered by name, optionally filtered by a search term.</summary>
    /// <param name="page">The page to read, starting at 1.</param>
    /// <param name="pageSize">How many profiles one page holds.</param>
    /// <param name="search">Text the profile name must contain, or null for no filter.</param>
    /// <param name="cancellationToken">Cancels the database query, for example when the HTTP request is aborted.</param>
    /// <returns>The page of profiles, plus the totals needed to show paging controls.</returns>
    Task<PagedResult<GetProfileList.ProfileListItemDto>> GetListAsync(
        int page,
        int pageSize,
        string? search,
        CancellationToken cancellationToken = default);

    /// <summary>Reads one profile by id.</summary>
    /// <param name="id">The profile's id.</param>
    /// <param name="cancellationToken">Cancels the database query.</param>
    /// <returns>The profile, or null when it does not exist.</returns>
    Task<GetProfileSingle.ProfileDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
