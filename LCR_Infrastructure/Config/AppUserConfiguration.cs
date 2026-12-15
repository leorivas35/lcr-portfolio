using LCR_Infrastructure.SecurityManager.AspNetIdentity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LCR_Infrastructure.Config;

/// <summary>Adds the AppUser columns to Identity's AspNetUsers table.</summary>
/// <remarks>
/// ApplicationContext finds this class automatically through
/// <c>ApplyConfigurationsFromAssembly</c>, so it never has to be registered by hand.
/// </remarks>
internal sealed class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    /// <summary>Maps the name columns and the owned address.</summary>
    /// <param name="builder">EF Core's builder for the AppUser entity.</param>
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        // Without a max length, strings become nvarchar(max), which cannot be indexed.
        builder.Property(u => u.FirstName).HasMaxLength(AppUser.NameMaxLength);
        builder.Property(u => u.LastName).HasMaxLength(AppUser.NameMaxLength);

        // Owned type: the address columns are stored in AspNetUsers, not in a table of their own.
        builder.OwnsOne(u => u.Address, AddressMapping.Configure);
    }
}
