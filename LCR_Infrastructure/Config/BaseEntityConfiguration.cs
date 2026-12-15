using LCR_Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LCR_Infrastructure.Config;

/// <summary>
/// Column rules every <see cref="BaseEntity"/> shares. Each entity configuration
/// derives from it and calls <c>base.Configure</c> first.
/// </summary>
/// <remarks>
/// This is the Template Method pattern: the base class does the common part and
/// each subclass overrides <see cref="Configure"/> to add its own rules.
/// It is abstract, so <c>ApplyConfigurationsFromAssembly</c> skips it.
/// </remarks>
/// <typeparam name="TEntity">The entity being configured.</typeparam>
internal abstract class BaseEntityConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
    where TEntity : BaseEntity
{
    /// <summary>Maps the key and the audit timestamps. Subclasses call it before their own rules.</summary>
    /// <param name="builder">EF Core's builder for the entity.</param>
    public virtual void Configure(EntityTypeBuilder<TEntity> builder)
    {
        builder.HasKey(e => e.Id);

        // Domain creates the id (Guid.CreateVersion7), so the database must not generate one.
        builder.Property(e => e.Id).ValueGeneratedNever();

        // Filled by AuditTimestampsInterceptor when changes are saved.
        builder.Property(e => e.CreatedAtUtc).IsRequired();
        builder.Property(e => e.UpdatedAtUtc);
    }
}
