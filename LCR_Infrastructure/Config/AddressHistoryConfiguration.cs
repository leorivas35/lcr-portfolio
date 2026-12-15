using LCR_Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LCR_Infrastructure.Config;

/// <summary>Maps <see cref="AddressHistory"/> to the AddressHistories table.</summary>
internal sealed class AddressHistoryConfiguration : BaseEntityConfiguration<AddressHistory>
{
    /// <summary>Sets the table name. The relationship to Profile is configured in ProfileConfiguration.</summary>
    /// <param name="builder">EF Core's builder for the AddressHistory entity.</param>
    public override void Configure(EntityTypeBuilder<AddressHistory> builder)
    {
        base.Configure(builder);

        builder.ToTable("AddressHistories");

        // AddressHistory has no properties yet. Map them here once the Domain class gets them.
    }
}
