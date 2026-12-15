using System.Linq.Expressions;
using LCR_Application.Common.Results;
using LCR_Application.Features.Profiles;
using LCR_Application.Features.Profiles.Queries;
using LCR_Domain.Entities;
using LCR_Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LCR_Infrastructure.Services.Profiles;

/// <summary>
/// Reads profiles for the API. Three rules for every read:
/// return DTOs (never entities), use AsNoTracking, and pass the CancellationToken
/// so a cancelled HTTP request also cancels its SQL query.
/// </summary>
/// <remarks>
/// It reads <see cref="ApplicationContext"/> directly instead of going through
/// IRepository: read paths only project data, so a repository adds nothing here.
/// </remarks>
/// <param name="context">The request's shared DbContext.</param>
internal sealed class ProfileReadService(ApplicationContext context) : IProfileReadService
{
    // Expressions, not delegates: EF Core translates them to SQL and reads only these columns.
    /// <summary>Maps a Profile to a list row. Translated to a SELECT of four columns.</summary>
    private static readonly Expression<Func<Profile, GetProfileList.ProfileListItemDto>> s_toListItem =
        p => new GetProfileList.ProfileListItemDto(p.Id, p.Name, p.Description, p.CreatedAtUtc);

    /// <summary>Maps a Profile to its details. The two Counts become SQL subqueries, so no files are loaded.</summary>
    private static readonly Expression<Func<Profile, GetProfileSingle.ProfileDto>> s_toDetail =
        p => new GetProfileSingle.ProfileDto(
            p.Id,
            p.Name,
            p.Description,
            p.Documents.Count,
            p.Images.Count,
            p.CreatedAtUtc,
            p.UpdatedAtUtc);

    /// <inheritdoc />
    public Task<PagedResult<GetProfileList.ProfileListItemDto>> GetListAsync(
        int page,
        int pageSize,
        string? search,
        CancellationToken cancellationToken = default)
    {
        var source = context.Profiles.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            source = source.Where(p => p.Name != null && p.Name.Contains(term));
        }

        // Id breaks ties so that pages stay stable when names repeat.
        return source
            .OrderBy(p => p.Name)
            .ThenBy(p => p.Id)
            .Select(s_toListItem)
            .ToPagedResultAsync(page, pageSize, cancellationToken);
    }

    /// <inheritdoc />
    public Task<GetProfileSingle.ProfileDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return context.Profiles
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(s_toDetail)
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task<ProfileOwner?> GetOwnerAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return context.Profiles
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new ProfileOwner(p.Id, p.OwnerId))
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Guid?> GetIdByOwnerAsync(string ownerId, CancellationToken cancellationToken = default)
    {
        // Guid? in the projection, so "no row" comes back as null instead of Guid.Empty.
        return await context.Profiles
            .AsNoTracking()
            .Where(p => p.OwnerId == ownerId)
            .Select(p => (Guid?)p.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task<GetProfileAddress.AddressDto?> GetOwnerAddressAsync(string ownerId, CancellationToken cancellationToken = default)
    {
        // The address is an owned type stored in AspNetUsers (Address_* columns).
        return context.Users
            .AsNoTracking()
            .Where(u => u.Id == ownerId && u.Address != null)
            .Select(u => new GetProfileAddress.AddressDto(
                u.Address!.Street,
                u.Address.City,
                u.Address.State,
                u.Address.PostalCode,
                u.Address.Country))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
