using LCR_Application.Common.Persistence;
using LCR_Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace LCR_Infrastructure.Data.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IRepository{TEntity}"/> for any entity.
/// It only stages changes: <see cref="IUnitOfWork.SaveChangesAsync"/> writes them.
/// </summary>
/// <remarks>
/// One open generic class (<c>GenericRepository&lt;&gt;</c>) serves every entity: DI registers it once
/// and builds <c>GenericRepository&lt;Profile&gt;</c> when a handler asks for <c>IRepository&lt;Profile&gt;</c>.
/// </remarks>
/// <typeparam name="TEntity">The entity this repository reads and writes.</typeparam>
/// <param name="context">The request's shared DbContext.</param>
internal sealed class GenericRepository<TEntity>(ApplicationContext context) : IRepository<TEntity>
    where TEntity : BaseEntity
{
    /// <summary>The table for <typeparamref name="TEntity"/>.</summary>
    private readonly DbSet<TEntity> _entities = context.Set<TEntity>();

    /// <summary>Starts a read-only query. Nothing runs until an async operator such as ToListAsync is called.</summary>
    /// <returns>A no-tracking query over the whole table.</returns>
    public IQueryable<TEntity> Query()
    {
        // Reads skip the change tracker: faster, and nothing is saved by accident.
        return _entities.AsNoTracking();
    }

    /// <summary>Loads one entity with change tracking, so edits to it are saved by UnitOfWork.</summary>
    /// <param name="id">The entity's id.</param>
    /// <param name="cancellationToken">Cancels the database query.</param>
    /// <returns>The tracked entity, or null when it does not exist.</returns>
    public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // FindAsync returns the tracked instance if it is already loaded, without a query.
        return await _entities.FindAsync([id], cancellationToken);
    }

    /// <summary>Checks whether an entity exists without loading it (SQL: SELECT CASE WHEN EXISTS ...).</summary>
    /// <param name="id">The entity's id.</param>
    /// <param name="cancellationToken">Cancels the database query.</param>
    /// <returns>True when a row with that id exists.</returns>
    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _entities.AnyAsync(e => e.Id == id, cancellationToken);
    }

    /// <summary>Marks a new entity for INSERT on the next save.</summary>
    /// <param name="entity">The entity to add.</param>
    public void Add(TEntity entity)
    {
        _entities.Add(entity);
    }

    /// <summary>Marks an entity for DELETE on the next save.</summary>
    /// <param name="entity">The entity to remove, usually loaded with GetByIdAsync.</param>
    public void Remove(TEntity entity)
    {
        _entities.Remove(entity);
    }
}
