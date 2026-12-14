namespace LCR_Infrastructure.Config;

/// <summary>
/// Names of the foreign keys that exist only in the EF Core model (shadow properties).
/// Keeping them in one place avoids typos between configurations and queries.
/// </summary>
internal static class ShadowKeys
{
    /// <summary>Column on AddressHistories, FileDocuments and FileImages that points to their Profile.</summary>
    public const string ProfileId = "ProfileId";
}
