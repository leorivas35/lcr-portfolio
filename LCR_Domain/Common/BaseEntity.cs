namespace LCR_Domain.Common;

/// <summary>
/// Base type for every entity persisted with Entity Framework Core.
/// Use it as a generic constraint (for example <c>where TEntity : BaseEntity</c>)
/// in repositories, specifications and model configuration.
/// </summary>
/// <remarks>
/// The Domain layer stays free of any EF Core reference. EF Core maps the
/// protected setters itself, and the Infrastructure layer is expected to fill
/// <see cref="CreatedAtUtc"/> and <see cref="UpdatedAtUtc"/> while saving changes.
/// </remarks>
public abstract class BaseEntity
{
    protected BaseEntity()
    {
        Id = Guid.CreateVersion7();
    }

    protected BaseEntity(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("The entity id cannot be empty.", nameof(id));
        }

        Id = id;
    }

    /// <summary>Primary key. EF Core picks it up by convention.</summary>
    public Guid Id { get; protected set; }

    /// <summary>When the entity was first saved, in UTC.</summary>
    public DateTime CreatedAtUtc { get; protected set; }

    /// <summary>When the entity was last saved, in UTC; null until it is first changed.</summary>
    public DateTime? UpdatedAtUtc { get; protected set; }
}
