using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace LCR_Infrastructure.SecurityManager.Jwt;

/// <summary>
/// Settings for the access tokens this API issues, read from the "Jwt" configuration
/// section with the Options pattern and checked when the app starts.
/// </summary>
/// <remarks>
/// <see cref="SigningKey"/> is a secret: keep it in Azure Key Vault (secret name "Jwt--SigningKey")
/// or, on a developer PC, in user secrets. Never in appsettings.json.
/// </remarks>
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    /// <summary>Who issues the token (the "iss" claim), for example "https://api.lcr-portfolio.example".</summary>
    [Required]
    public string Issuer { get; set; } = string.Empty;

    /// <summary>Who the token is for (the "aud" claim), for example "lcr-portfolio-angular".</summary>
    [Required]
    public string Audience { get; set; } = string.Empty;

    /// <summary>HMAC-SHA256 key. At least 32 characters (256 bits).</summary>
    [Required]
    [MinLength(32)]
    public string SigningKey { get; set; } = string.Empty;

    /// <summary>How long an access token is valid, in minutes.</summary>
    [Range(1, 24 * 60)]
    public int AccessTokenMinutes { get; set; } = 60;

    /// <summary>The key used both to sign tokens (JwtTokenService) and to validate them (JwtBearer in the API).</summary>
    public SymmetricSecurityKey CreateSigningKey() => new(Encoding.UTF8.GetBytes(SigningKey));
}
