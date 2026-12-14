namespace LCR_Application.Common.Persistence;

/// <summary>
/// Commits every change tracked by the repositories in one transaction.
/// Implemented by Infrastructure, usually by the DbContext itself.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
