using System.ComponentModel.DataAnnotations;

namespace LCR_API.Common;

/// <summary>Origins allowed to call the API from a browser, read from the "Cors" section (Options pattern).</summary>
public sealed class CorsSettings : IValidatableObject
{
    public const string SectionName = "Cors";

    /// <summary>The CORS policy the Angular client uses.</summary>
    public const string PolicyName = "AngularClient";

    /// <summary>For example ["http://localhost:4200"] in Development and the deployed Angular URL in Production.</summary>
    public string[] AllowedOrigins { get; set; } = [];

    /// <inheritdoc />
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        foreach (var origin in AllowedOrigins)
        {
            if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri) || uri.AbsolutePath != "/")
            {
                yield return new ValidationResult(
                    $"'{origin}' is not an origin such as http://localhost:4200 (scheme, host and port, no path).",
                    [nameof(AllowedOrigins)]);
            }
        }
    }
}
