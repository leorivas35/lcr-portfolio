using LCR_Domain.Common;

namespace LCR_Infrastructure.Config;

/// <summary>Column sizes FileDocument and FileImage share, so both tables stay identical. The values live in Domain.</summary>
internal static class StoredFileColumns
{
    /// <summary>Longest display name, in characters.</summary>
    public const int NameMaxLength = StoredFileEntity.NameMaxLength;

    /// <summary>Longest description, in characters.</summary>
    public const int DescriptionMaxLength = StoredFileEntity.DescriptionMaxLength;

    /// <summary>The longest file name Windows accepts.</summary>
    public const int OriginalNameMaxLength = StoredFileEntity.OriginalNameMaxLength;

    /// <summary>Longest MIME type.</summary>
    public const int ContentTypeMaxLength = StoredFileEntity.ContentTypeMaxLength;
}
