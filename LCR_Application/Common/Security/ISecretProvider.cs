namespace LCR_Application.Common.Security;

/// <summary>
/// Reads passwords, keys and other sensitive values at run time. Infrastructure reads them
/// from Azure Key Vault when a vault is configured, and from configuration (user secrets,
/// environment variables) otherwise.
/// </summary>
/// <remarks>
/// Most secrets reach the app as configuration values through the Key Vault configuration
/// provider. Use this interface for secrets read on demand, such as a key for a third-party API.
/// </remarks>
public interface ISecretProvider
{
    /// <summary>Returns the secret's value, or null when it does not exist.</summary>
    /// <param name="name">The secret name, for example "Smtp--Password" (Key Vault) or "Smtp:Password" (configuration).</param>
    Task<string?> GetSecretAsync(string name, CancellationToken cancellationToken = default);
}
