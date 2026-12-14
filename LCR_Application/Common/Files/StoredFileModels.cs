using LCR_Domain.Common;

namespace LCR_Application.Common.Files;

/// <summary>Which table a file lives in.</summary>
public enum StoredFileKind
{
    /// <summary>Anything that is not an image: resumes, PDFs, music, ... (FileDocuments table).</summary>
    Document = 0,

    /// <summary>Any "image/*" content type (FileImages table).</summary>
    Image = 1,
}

public static class StoredFileKinds
{
    /// <summary>Images go to FileImages; every other content type goes to FileDocuments.</summary>
    public static StoredFileKind FromContentType(string? contentType) =>
        contentType is not null && contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase)
            ? StoredFileKind.Image
            : StoredFileKind.Document;
}

/// <summary>A file uploaded by the client. The caller owns and disposes <see cref="Content"/>.</summary>
/// <param name="Content">The uploaded bytes.</param>
/// <param name="FileName">The client's file name, such as "resume.pdf".</param>
/// <param name="ContentType">The MIME type the client sent.</param>
/// <param name="Length">Size in bytes, as the client reported it.</param>
public sealed record FileUpload(Stream Content, string FileName, string ContentType, long Length);

/// <summary>File metadata returned to the client. The bytes are downloaded separately.</summary>
public sealed record StoredFileDto(
    Guid Id,
    StoredFileKind Kind,
    string Name,
    string Description,
    string? OriginalName,
    string ContentType,
    long? FileSize,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);

/// <summary>A file's metadata plus the id of the user who owns it, for access checks.</summary>
public sealed record StoredFileRecord(StoredFileDto File, string? OwnerId);

/// <summary>A file ready to be streamed to the client. The receiver disposes <see cref="Content"/>.</summary>
public sealed record FileDownload(Stream Content, string ContentType, string FileName, long? Length);

/// <summary>New values for an existing file. A null <see cref="Content"/> keeps the current bytes.</summary>
public sealed record StoredFileChanges(
    string Name,
    string Description,
    string? OriginalName = null,
    string? ContentType = null,
    byte[]? Content = null);

internal static class StoredFileMapper
{
    public static StoredFileDto ToDto(StoredFileEntity file, StoredFileKind kind) => new(
        file.Id,
        kind,
        file.Name,
        file.Description,
        file.OriginalName,
        file.ContentType,
        file.FileSize,
        file.CreatedAtUtc,
        file.UpdatedAtUtc);
}
