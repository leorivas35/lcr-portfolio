namespace LCR_Domain.ValueObjects;

/// <summary>
/// A postal address. It has no identity of its own: two addresses with the same
/// values are the same address. Infrastructure stores it as an EF Core owned type,
/// so its columns live in the table of the entity that owns it.
/// </summary>
/// <remarks>
/// The properties use <c>init</c> instead of <c>set</c>: an address is assigned whole
/// (<c>user.Address = new Address { ... }</c>) and not edited field by field, which is
/// how value objects are meant to behave.
/// </remarks>
public sealed class Address
{
    /// <summary>Longest street line, in characters. Infrastructure uses it as the column size.</summary>
    public const int StreetMaxLength = 200;

    /// <summary>Longest city name, in characters.</summary>
    public const int CityMaxLength = 100;

    /// <summary>Longest state, province or region name, in characters.</summary>
    public const int StateMaxLength = 100;

    /// <summary>Longest postal or ZIP code, in characters.</summary>
    public const int PostalCodeMaxLength = 20;

    /// <summary>Longest country name, in characters.</summary>
    public const int CountryMaxLength = 100;

    /// <summary>Street and number, for example "123 Main St, Apt 4". Required.</summary>
    public required string Street { get; init; }

    /// <summary>City or town. Required.</summary>
    public required string City { get; init; }

    /// <summary>State, province or region. Optional, because not every country has one.</summary>
    public string? State { get; init; }

    /// <summary>Postal or ZIP code. Optional, because not every country uses one.</summary>
    public string? PostalCode { get; init; }

    /// <summary>Country name. Required.</summary>
    public required string Country { get; init; }
}
