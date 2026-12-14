namespace LCR_Infrastructure.Services.Secrets;

/// <summary>
/// Where the Azure Key Vault is, read from the "KeyVault" configuration section.
/// Leave <see cref="VaultUri"/> empty to run without a vault (developer PC with user secrets).
/// </summary>
public sealed class KeyVaultOptions
{
    public const string SectionName = "KeyVault";

    /// <summary>For example "https://lcr-portfolio-kv.vault.azure.net/".</summary>
    public string? VaultUri { get; set; }

    /// <summary>How often configuration values from the vault are reloaded. Null turns reloading off.</summary>
    public TimeSpan? ReloadInterval { get; set; } = TimeSpan.FromMinutes(30);

    /// <summary>How long <c>ISecretProvider</c> keeps a secret in memory before asking the vault again.</summary>
    public TimeSpan SecretCacheDuration { get; set; } = TimeSpan.FromMinutes(5);

    /// <summary>
    /// Client id of a user-assigned managed identity. Leave empty to use the App Service's
    /// system-assigned identity, or your Azure CLI / Visual Studio sign-in on a developer PC.
    /// </summary>
    public string? ManagedIdentityClientId { get; set; }

    public bool IsConfigured => !string.IsNullOrWhiteSpace(VaultUri);
}
