using LCR_Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LCR_Infrastructure.Config;

/// <summary>
/// Shared column rules for the <see cref="Address"/> owned type, so every owner
/// maps it the same way.
/// </summary>
internal static class AddressMapping
{
    /// <summary>
    /// Sets the size and column name of each address field. Pass it to <c>OwnsOne</c>,
    /// for example <c>builder.OwnsOne(u => u.Address, AddressMapping.Configure)</c>.
    /// </summary>
    /// <typeparam name="TOwner">The entity that owns the address, such as AppUser.</typeparam>
    /// <param name="address">The builder EF Core hands over for the owned address.</param>
    public static void Configure<TOwner>(OwnedNavigationBuilder<TOwner, Address> address)
        where TOwner : class
    {
        // Explicit column names (Address_Street, ...) keep the table readable and stable
        // even if a property is renamed later.
        address.Property(a => a.Street).HasMaxLength(Address.StreetMaxLength).HasColumnName("Address_Street");
        address.Property(a => a.City).HasMaxLength(Address.CityMaxLength).HasColumnName("Address_City");
        address.Property(a => a.State).HasMaxLength(Address.StateMaxLength).HasColumnName("Address_State");
        address.Property(a => a.PostalCode).HasMaxLength(Address.PostalCodeMaxLength).HasColumnName("Address_PostalCode");
        address.Property(a => a.Country).HasMaxLength(Address.CountryMaxLength).HasColumnName("Address_Country");
    }
}
