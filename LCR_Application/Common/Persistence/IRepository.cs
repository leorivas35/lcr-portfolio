using LCR_Domain.Common;

namespace LCR_Application.Common.Persistence;

/// <summary>
/// Persistence for one aggregate type. Implemented by Infrastructure over EF Core.
/// Changes are written only when <see cref="IUnitOfWork.SaveChangesAsync"/> runs.
/// </summary>
public interface IRepository<TEntity>
    where TEntity : BaseEntity
{
    /// <summary>
    /// A no-tracking query for reads. Handlers project it to DTOs and run it with
    /// EF Core's async operators (ToListAsync, CountAsync, FirstOrDefaultAsync).
    /// </summary>
    IQueryable<TEntity> Query();

    /// <summary>Loads a tracked entity for a change, or null when it does not exist.</summary>
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);

    void Add(TEntity entity);

    void Remove(TEntity entity);
}
