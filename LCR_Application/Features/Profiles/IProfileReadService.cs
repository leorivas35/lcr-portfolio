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

    /// <summary>Finds who owns a profile, for access checks.</summary>
    /// <param name="id">The profile's id.</param>
    /// <param name="cancellationToken">Cancels the database query.</param>
    /// <returns>The owner, or null when the profile does not exist.</returns>
    Task<ProfileOwner?> GetOwnerAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Finds the profile a user account owns.</summary>
    /// <param name="ownerId">The user's id.</param>
    /// <param name="cancellationToken">Cancels the database query.</param>
    /// <returns>The profile id, or null when the user has no profile.</returns>
    Task<Guid?> GetIdByOwnerAsync(string ownerId, CancellationToken cancellationToken = default);

    /// <summary>Reads the postal address of the user who owns a profile.</summary>
    /// <param name="ownerId">The user's id.</param>
    /// <param name="cancellationToken">Cancels the database query.</param>
    /// <returns>The address, or null when the user has none.</returns>
    Task<GetProfileAddress.AddressDto?> GetOwnerAddressAsync(string ownerId, CancellationToken cancellationToken = default);
}

/// <summary>A profile id and the id of the user who owns it (null when no account owns it).</summary>
public sealed record ProfileOwner(Guid ProfileId, string? OwnerId);
