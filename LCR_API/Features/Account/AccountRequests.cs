using System.ComponentModel.DataAnnotations;
using LCR_Application.Features.Profiles.Commands;

namespace LCR_API.Features.Account;

/// <summary>Body of POST api/account/register.</summary>
public sealed class RegisterRequest
{
    /// <summary>The email, also used as the user name.</summary>
    [Required]
    [EmailAddress]
    [StringLength(Register.EmailMaxLength)]
    public string Email { get; set; } = string.Empty;

    /// <summary>At least 8 characters with an upper-case letter, a lower-case letter, a digit and a symbol.</summary>
    [Required]
    [StringLength(Register.PasswordMaxLength, MinimumLength = Register.PasswordMinLength)]
    public string Password { get; set; } = string.Empty;

    /// <summary>The name shown on the profile.</summary>
    [Required]
    [StringLength(CreateProfile.NameMaxLength)]
    public string Name { get; set; } = string.Empty;
}

/// <summary>Body of POST api/account/login.</summary>
public sealed class LoginRequest
{
    [Required]
    [EmailAddress]
    [StringLength(Register.EmailMaxLength)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(Register.PasswordMaxLength)]
    public string Password { get; set; } = string.Empty;
}
