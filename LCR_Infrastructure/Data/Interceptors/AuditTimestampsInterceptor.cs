using LCR_Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace LCR_Infrastructure.Data.Interceptors;

/// <summary>
/// Fills <see cref="BaseEntity.CreatedAtUtc"/> and <see cref="BaseEntity.UpdatedAtUtc"/>
/// just before EF Core writes changes. Their setters are protected, so they are set
/// through the change tracker instead of the properties.
/// </summary>
/// <remarks>
/// An interceptor is a hook EF Core calls around its own operations. Doing this here,
/// instead of in every handler, means no command can forget to set the timestamps.
/// </remarks>
/// <param name="timeProvider">The clock. Injected so tests can use a fake time.</param>
internal sealed class AuditTimestampsInterceptor(TimeProvider timeProvider) : SaveChangesInterceptor
{
    /// <summary>Runs before a synchronous <c>SaveChanges</c>.</summary>
    /// <param name="eventData">Gives access to the DbContext being saved.</param>
    /// <param name="result">EF Core's pending result, passed on unchanged.</param>
    /// <returns>The result from the base class, so the save continues normally.</returns>
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Stamp(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    /// <summary>Runs before <c>SaveChangesAsync</c>, the path UnitOfWork uses.</summary>
    /// <param name="eventData">Gives access to the DbContext being saved.</param>
    /// <param name="result">EF Core's pending result, passed on unchanged.</param>
    /// <param name="cancellationToken">Cancels the save.</param>
    /// <returns>The result from the base class, so the save continues normally.</returns>
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        Stamp(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    /// <summary>Sets CreatedAtUtc on new entities and UpdatedAtUtc on changed ones.</summary>
    /// <param name="context">The context being saved; null only in unusual EF Core events.</param>
    private void Stamp(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;

        foreach (var entry in context.ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Property(e => e.CreatedAtUtc).CurrentValue = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Property(e => e.UpdatedAtUtc).CurrentValue = now;
            }
        }
    }
}
