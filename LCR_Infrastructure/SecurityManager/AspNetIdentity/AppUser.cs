using LCR_Domain.ValueObjects;
using Microsoft.AspNetCore.Identity;

namespace LCR_Infrastructure.SecurityManager.AspNetIdentity;

/// <summary>
/// The signed-in user. It lives in Infrastructure because it inherits from
/// ASP.NET Core Identity's <see cref="IdentityUser"/>, and Domain must stay free of frameworks.
/// </summary>
/// <remarks>
/// <see cref="IdentityUser"/> already brings Id, UserName, Email, PasswordHash and the other
/// login columns. This class only adds the extra profile fields stored in the AspNetUsers table.
/// </remarks>
public class AppUser : IdentityUser
{
    /// <summary>Longest first or last name, in characters. AppUserConfiguration uses it as the column size.</summary>
    public const int NameMaxLength = 100;

    /// <summary>The user's given name. Optional.</summary>
    public string? FirstName { get; set; }

    /// <summary>The user's family name. Optional.</summary>
    public string? LastName { get; set; }

    /// <summary>The user's current postal address, or null when none is known. Stored as Address_* columns.</summary>
    public Address? Address { get; set; }
}
