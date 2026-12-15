using LCR_Application.Features.Profiles.Commands;
using LCR_Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LCR_Infrastructure.Config;

/// <summary>Maps <see cref="Profile"/>, the aggregate root, to the Profiles table and its relationships.</summary>
internal sealed class ProfileConfiguration : BaseEntityConfiguration<Profile>
{
    /// <summary>Sets the table, column sizes, index and the three one-to-many relationships.</summary>
    /// <param name="builder">EF Core's builder for the Profile entity.</param>
    public override void Configure(EntityTypeBuilder<Profile> builder)
    {
        base.Configure(builder);

        builder.ToTable("Profiles");

        // Same limits the Application validators enforce, read from the same constants.
        builder.Property(p => p.Name).HasMaxLength(CreateProfile.NameMaxLength);
        builder.Property(p => p.Description).HasMaxLength(CreateProfile.DescriptionMaxLength);

        // GetProfileList filters and sorts by name, so an index makes those queries fast.
        builder.HasIndex(p => p.Name);

        // One profile per user account. The filter lets profiles that no account owns coexist.
        builder.Property(p => p.OwnerId).HasMaxLength(Profile.OwnerIdMaxLength);
        builder.HasIndex(p => p.OwnerId)
            .IsUnique()
            .HasFilter("[OwnerId] IS NOT NULL");

        // The children are part of the Profile aggregate: deleting a profile deletes them.
        // The foreign key is a shadow property (it exists in the database and the EF model,
        // not in the C# class), because the Domain classes do not expose it.
        builder.HasMany(p => p.AddressHistories)
            .WithOne()
            .HasForeignKey(ShadowKeys.ProfileId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Documents)
            .WithOne()
            .HasForeignKey(ShadowKeys.ProfileId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Images)
            .WithOne()
            .HasForeignKey(ShadowKeys.ProfileId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
