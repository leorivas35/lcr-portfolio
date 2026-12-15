using LCR_Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LCR_Infrastructure.Config;

/// <summary>Maps <see cref="FileImage"/> to the FileImages table. The relationship to Profile is configured in ProfileConfiguration.</summary>
internal sealed class FileImageConfiguration : StoredFileConfiguration<FileImage>
{
    /// <summary>Sets the table name; the columns come from <see cref="StoredFileConfiguration{TEntity}"/>.</summary>
    /// <param name="builder">EF Core's builder for the FileImage entity.</param>
    public override void Configure(EntityTypeBuilder<FileImage> builder)
    {
        base.Configure(builder);

        builder.ToTable("FileImages");
    }
}
