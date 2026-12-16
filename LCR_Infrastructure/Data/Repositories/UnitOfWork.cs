using LCR_Application.Common.Persistence;

namespace LCR_Infrastructure.Data.Repositories;

/// <summary>
/// Commits everything the repositories staged in one database transaction.
/// Repositories and this class share one scoped <see cref="ApplicationContext"/>
/// per HTTP request, which is what makes them one unit of work.
/// </summary>
/// <param name="context">The request's shared DbContext.</param>
internal sealed class UnitOfWork(ApplicationContext context) : IUnitOfWork
{
    /// <summary>Writes every pending INSERT, UPDATE and DELETE to the database.</summary>
    /// <param name="cancellationToken">Cancels the save.</param>
    /// <returns>How many rows were written.</returns>
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}
