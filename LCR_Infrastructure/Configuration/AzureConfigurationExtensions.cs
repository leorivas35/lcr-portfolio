using Azure.Core;
using Azure.Extensions.AspNetCore.Configuration.Secrets;
using Azure.Identity;
using LCR_Infrastructure.Services.Secrets;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.AzureAppConfiguration;
using Microsoft.Extensions.Hosting;

namespace LCR_Infrastructure.Configuration;

/// <summary>
/// Adds the Azure configuration providers to <c>builder.Configuration</c>. Each one is
/// added only when its address is configured, so a developer PC runs with JSON files,
/// user secrets and environment variables alone.
/// </summary>
/// <remarks>
/// Order of precedence, lowest to highest (a later source overrides an earlier one):
/// appsettings.json, appsettings.{Environment}.json, user secrets (Development),
/// environment variables (including App Service app settings and the SQLCONNSTR_,
/// SQLAZURECONNSTR_, CUSTOMCONNSTR_ ... connection string prefixes), command line,
/// Azure App Configuration, then Azure Key Vault, so a secret in the vault always wins.
/// </remarks>
public static class AzureConfigurationExtensions
{
    /// <summary>Configuration key of the App Configuration store's endpoint.</summary>
    public const string AppConfigurationEndpointKey = "AppConfiguration:Endpoint";

    /// <summary>Adds Azure App Configuration and Azure Key Vault when they are configured.</summary>
    /// <param name="configuration">The builder's configuration manager.</param>
    /// <param name="environment">The hosting environment; its name selects App Configuration labels.</param>
    /// <returns>The same configuration manager.</returns>
    public static IConfigurationManager AddAzureConfigurationSources(
        this IConfigurationManager configuration,
        IHostEnvironment environment)
    {
        var keyVault = configuration.GetSection(KeyVaultOptions.SectionName).Get<KeyVaultOptions>() ?? new KeyVaultOptions();
        var appConfigEndpoint = configuration[AppConfigurationEndpointKey];

        if (!keyVault.IsConfigured && string.IsNullOrWhiteSpace(appConfigEndpoint))
        {
            return configuration;
        }

        var credential = CreateCredential(keyVault);

        if (!string.IsNullOrWhiteSpace(appConfigEndpoint))
        {
            configuration.AddAzureAppConfiguration(options => options
                .Connect(new Uri(appConfigEndpoint), credential)
                // Unlabelled keys first, then keys labelled with the environment name override them.
                .Select(KeyFilter.Any, LabelFilter.Null)
                .Select(KeyFilter.Any, environment.EnvironmentName)
                // Key Vault references stored in App Configuration are resolved with the same identity.
                .ConfigureKeyVault(kv => kv.SetCredential(credential)));
        }

        if (keyVault.IsConfigured)
        {
            // Secret "ConnectionStrings--DefaultConnection" becomes ConnectionStrings:DefaultConnection.
            configuration.AddAzureKeyVault(
                new Uri(keyVault.VaultUri!),
                credential,
                new AzureKeyVaultConfigurationOptions { ReloadInterval = keyVault.ReloadInterval });
        }

        return configuration;
    }

    /// <summary>
    /// Managed identity in Azure; Azure CLI, Visual Studio or environment credentials on a developer PC.
    /// </summary>
    public static TokenCredential CreateCredential(KeyVaultOptions keyVault) =>
        new DefaultAzureCredential(new DefaultAzureCredentialOptions
        {
            ManagedIdentityClientId = string.IsNullOrWhiteSpace(keyVault.ManagedIdentityClientId) ? null : keyVault.ManagedIdentityClientId,
        });
}
