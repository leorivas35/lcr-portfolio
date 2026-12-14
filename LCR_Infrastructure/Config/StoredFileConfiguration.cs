using LCR_Domain.Common;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LCR_Infrastructure.Config;

/// <summary>
/// Column rules every <see cref="StoredFileEntity"/> shares. FileDocumentConfiguration and
/// FileImageConfiguration derive from it and only set their table name.
/// </summary>
/// <typeparam name="TEntity">FileDocument or FileImage.</typeparam>
internal abstract class StoredFileConfiguration<TEntity> : BaseEntityConfiguration<TEntity>
    where TEntity : StoredFileEntity
{
    /// <summary>Maps the metadata columns and the varbinary(max) Content column.</summary>
    /// <param name="builder">EF Core's builder for the entity.</param>
    public override void Configure(EntityTypeBuilder<TEntity> builder)
    {
        base.Configure(builder);

        builder.Property(f => f.Name).IsRequired().HasMaxLength(StoredFileColumns.NameMaxLength);
        builder.Property(f => f.Description).IsRequired().HasMaxLength(StoredFileColumns.DescriptionMaxLength);
        builder.Property(f => f.OriginalName).HasMaxLength(StoredFileColumns.OriginalNameMaxLength);
        builder.Property(f => f.ContentType).IsRequired().HasMaxLength(StoredFileColumns.ContentTypeMaxLength);

        // varbinary(max). Downloads stream it with SqlDataReader.GetStream (see StoredFileStore).
        builder.Property(f => f.Content).IsRequired();
    }
}
