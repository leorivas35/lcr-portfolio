using System.Collections.Concurrent;
using Azure;
using Azure.Security.KeyVault.Secrets;
using LCR_Application.Common.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace LCR_Infrastructure.Services.Secrets;

/// <summary>Reads secrets from Azure Key Vault on demand, with a short in-memory cache.</summary>
/// <param name="client">The vault client, authenticated with a managed identity.</param>
/// <param name="options">The KeyVault settings.</param>
/// <param name="timeProvider">The clock, for cache expiry.</param>
internal sealed class KeyVaultSecretProvider(SecretClient client, IOptions<KeyVaultOptions> options, TimeProvider timeProvider)
    : ISecretProvider
{
    private readonly ConcurrentDictionary<string, (string? Value, DateTimeOffset ExpiresAt)> _cache = new(StringComparer.OrdinalIgnoreCase);

    /// <inheritdoc />
    public async Task<string?> GetSecretAsync(string name, CancellationToken cancellationToken = default)
    {
        // Key Vault names cannot hold ':'; "--" is the configuration provider's separator.
        var vaultName = name.Replace(":", "--", StringComparison.Ordinal);
        var now = timeProvider.GetUtcNow();

        if (_cache.TryGetValue(vaultName, out var cached) && cached.ExpiresAt > now)
        {
            return cached.Value;
        }

        string? value;
        try
        {
            value = (await client.GetSecretAsync(vaultName, cancellationToken: cancellationToken)).Value.Value;
        }
        catch (RequestFailedException ex) when (ex.Status == 404)
        {
            value = null;
        }

        _cache[vaultName] = (value, now + options.Value.SecretCacheDuration);
        return value;
    }
}

/// <summary>Reads secrets from configuration (user secrets, environment variables) when no vault is configured.</summary>
/// <param name="configuration">The app's configuration.</param>
internal sealed class ConfigurationSecretProvider(IConfiguration configuration) : ISecretProvider
{
    /// <inheritdoc />
    public Task<string?> GetSecretAsync(string name, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(configuration[name.Replace("--", ":", StringComparison.Ordinal)]);
    }
}
