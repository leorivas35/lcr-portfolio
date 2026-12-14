namespace LCR_Infrastructure.Config;

/// <summary>Column sizes FileDocument and FileImage share, so both tables stay identical.</summary>
internal static class StoredFileColumns
{
    /// <summary>Longest display name, in characters.</summary>
    public const int NameMaxLength = 200;

    /// <summary>Longest description, in characters.</summary>
    public const int DescriptionMaxLength = 2000;

    /// <summary>The longest file name Windows accepts.</summary>
    public const int OriginalNameMaxLength = 260;
}
