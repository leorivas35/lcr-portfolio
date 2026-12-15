using Microsoft.EntityFrameworkCore;

namespace LCR_Application.Common.Results;

public static class PagingExtensions
{
    /// <summary>Largest page size a list query accepts.</summary>
    public const int MaxPageSize = 100;

    /// <summary>
    /// Counts the query, then reads one page of it. The query must already be ordered,
    /// or the pages are not stable.
    /// </summary>
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<T>(items, page, pageSize, totalCount);
    }
}
