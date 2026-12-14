using FluentValidation;
using LCR_Application.Common.Messaging;
using LCR_Application.Common.Results;

namespace LCR_Application.Features.Profiles.Queries;

/// <summary>Reads one page of profiles, ordered by name, optionally filtered by a search term.</summary>
public static class GetProfileList
{
    /// <summary>The request: which page to read and an optional name filter.</summary>
    /// <param name="Page">The page to read, starting at 1.</param>
    /// <param name="PageSize">How many profiles one page holds (1 to <see cref="PagingExtensions.MaxPageSize"/>).</param>
    /// <param name="Search">Text the profile name must contain, or null for all profiles.</param>
    public sealed record Query(int Page = 1, int PageSize = 20, string? Search = null)
        : IQuery<PagedResult<ProfileListItemDto>>;

    /// <summary>One row of the list: only the columns a list screen needs.</summary>
    public sealed record ProfileListItemDto(Guid Id, string? Name, string? Description, DateTime CreatedAtUtc);

    /// <summary>Rejects bad paging values before any database work happens.</summary>
    internal sealed class Validator : AbstractValidator<Query>
    {
        /// <summary>Declares the rules: page at least 1, page size within limits, search at most 100 characters.</summary>
        public Validator()
        {
            RuleFor(q => q.Page)
                .GreaterThanOrEqualTo(1);

            RuleFor(q => q.PageSize)
                .InclusiveBetween(1, PagingExtensions.MaxPageSize);

            RuleFor(q => q.Search)
                .MaximumLength(100);
        }
    }

    /// <summary>
    /// Runs the query. The reading itself is delegated to <see cref="IProfileReadService"/>,
    /// which Infrastructure implements; this handler only adapts the answer to a <see cref="Result{TValue}"/>.
    /// Validation and logging wrap it through the decorators registered in DependencyInjection.
    /// </summary>
    /// <param name="profiles">The read service, injected by the DI container.</param>
    internal sealed class Handler(IProfileReadService profiles)
        : IQueryHandler<Query, PagedResult<ProfileListItemDto>>
    {
        /// <summary>Reads the requested page of profiles.</summary>
        /// <param name="query">Page number, page size and optional search term.</param>
        /// <param name="cancellationToken">Cancels the database query.</param>
        /// <returns>A successful result holding the page (an empty page is still a success).</returns>
        public async Task<Result<PagedResult<ProfileListItemDto>>> HandleAsync(
            Query query,
            CancellationToken cancellationToken = default)
        {
            return await profiles.GetListAsync(query.Page, query.PageSize, query.Search, cancellationToken);
        }
    }
}
