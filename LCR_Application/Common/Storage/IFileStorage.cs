namespace LCR_Application.Common.Storage;

/// <summary>
/// Stores the bytes of uploaded files (documents, images) outside the database.
/// Implemented by Infrastructure: local disk, Azure Blob Storage, and so on.
/// The database keeps only the metadata and the <see cref="StoredFile.Key"/>.
/// </summary>
public interface IFileStorage
{
    /// <summary>Saves the content and returns the key that finds it again.</summary>
    Task<StoredFile> SaveAsync(
        Stream content,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default);

    /// <summary>Opens the content for reading, or returns null when the key is unknown. The caller disposes the stream.</summary>
    Task<Stream?> OpenReadAsync(string key, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>Deletes the content. Deleting a key that does not exist is not an error.</summary>
    Task DeleteAsync(string key, CancellationToken cancellationToken = default);
}

/// <summary>What storage returns after a save.</summary>
public sealed record StoredFile(string Key, string FileName, string ContentType, long Size);
