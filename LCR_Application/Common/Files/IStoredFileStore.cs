using LCR_Domain.Common;

namespace LCR_Application.Common.Files;

/// <summary>
/// Database access for one file table (FileDocuments or FileImages). Infrastructure
/// implements it over EF Core, plus a streaming read of the bytes.
/// </summary>
/// <typeparam name="TEntity">FileDocument or FileImage.</typeparam>
public interface IStoredFileStore<TEntity>
    where TEntity : StoredFileEntity
{
    /// <summary>The kind of file this table holds.</summary>
    StoredFileKind Kind { get; }

    /// <summary>Reads the metadata and the owner's user id, without the bytes.</summary>
    /// <returns>The file, or null when it does not exist.</returns>
    Task<StoredFileRecord?> FindAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Opens the bytes as a stream read straight from the database, so large files are not buffered in memory.</summary>
    /// <returns>A stream the caller disposes, or null when the file does not exist.</returns>
    Task<Stream?> OpenContentAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Stages a new file under a profile. <c>IUnitOfWork.SaveChangesAsync</c> writes it.</summary>
    void Add(TEntity file, Guid profileId);

    /// <summary>Writes the changes straight away, without loading the current bytes.</summary>
    /// <returns>True when the file existed and was updated.</returns>
    Task<bool> UpdateAsync(Guid id, StoredFileChanges changes, CancellationToken cancellationToken = default);
}
