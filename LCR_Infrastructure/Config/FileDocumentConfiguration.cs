using LCR_Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LCR_Infrastructure.Config;

/// <summary>Maps <see cref="FileDocument"/> to the FileDocuments table. The relationship to Profile is configured in ProfileConfiguration.</summary>
internal sealed class FileDocumentConfiguration : StoredFileConfiguration<FileDocument>
{
    /// <summary>Sets the table name; the columns come from <see cref="StoredFileConfiguration{TEntity}"/>.</summary>
    /// <param name="builder">EF Core's builder for the FileDocument entity.</param>
    public override void Configure(EntityTypeBuilder<FileDocument> builder)
    {
        base.Configure(builder);

        builder.ToTable("FileDocuments");
    }
}
