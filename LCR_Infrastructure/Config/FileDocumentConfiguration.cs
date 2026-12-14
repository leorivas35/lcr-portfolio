using LCR_Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LCR_Infrastructure.Config;

/// <summary>Maps <see cref="FileDocument"/> to the FileDocuments table.</summary>
internal sealed class FileDocumentConfiguration : BaseEntityConfiguration<FileDocument>
{
    /// <summary>Sets the table name and the column sizes. The relationship to Profile is configured in ProfileConfiguration.</summary>
    /// <param name="builder">EF Core's builder for the FileDocument entity.</param>
    public override void Configure(EntityTypeBuilder<FileDocument> builder)
    {
        base.Configure(builder);

        builder.ToTable("FileDocuments");

        builder.Property(f => f.Name).IsRequired().HasMaxLength(StoredFileColumns.NameMaxLength);
        builder.Property(f => f.Description).IsRequired().HasMaxLength(StoredFileColumns.DescriptionMaxLength);
        builder.Property(f => f.OriginalName).HasMaxLength(StoredFileColumns.OriginalNameMaxLength);
    }
}
