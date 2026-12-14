using LCR_Application.Common.Storage;
using Microsoft.Extensions.Options;

namespace LCR_Infrastructure.Services.Storage;

/// <summary>
/// Keeps uploaded files on the local disk. Good for development; swap in a cloud
/// implementation of <see cref="IFileStorage"/> (for example Azure Blob Storage)
/// without touching Application code.
/// </summary>
internal sealed class LocalFileStorage : IFileStorage
{
    /// <summary>Full path of the folder that holds every stored file.</summary>
    private readonly string _rootPath;

    /// <summary>Resolves the root folder from configuration and creates it if it is missing.</summary>
    /// <param name="options">The FileStorage settings, bound from configuration by DI.</param>
    public LocalFileStorage(IOptions<LocalFileStorageOptions> options)
    {
        _rootPath = Path.GetFullPath(options.Value.RootPath, AppContext.BaseDirectory);
        Directory.CreateDirectory(_rootPath);
    }

    /// <inheritdoc />
    public async Task<StoredFile> SaveAsync(
        Stream content,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        // The key never uses the client's file name, so it cannot point outside the root folder.
        var extension = Path.GetExtension(fileName);
        var key = $"{DateTime.UtcNow:yyyy/MM}/{Guid.CreateVersion7():N}{extension}";
        var path = ResolvePath(key);

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        await using var target = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true);
        await content.CopyToAsync(target, cancellationToken);

        return new StoredFile(key, Path.GetFileName(fileName), contentType, target.Length);
    }

    /// <inheritdoc />
    public Task<Stream?> OpenReadAsync(string key, CancellationToken cancellationToken = default)
    {
        var path = ResolvePath(key);
        Stream? stream = File.Exists(path)
            ? new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, useAsync: true)
            : null;

        return Task.FromResult(stream);
    }

    /// <inheritdoc />
    public Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(File.Exists(ResolvePath(key)));
    }

    /// <inheritdoc />
    public Task DeleteAsync(string key, CancellationToken cancellationToken = default)
    {
        // File.Delete does nothing when the file does not exist.
        File.Delete(ResolvePath(key));
        return Task.CompletedTask;
    }

    /// <summary>Turns a key into a full path, refusing keys such as "../secret" that escape the root.</summary>
    /// <param name="key">A key returned by SaveAsync, such as "2026/12/0193....pdf".</param>
    /// <returns>The full path of the file inside the root folder.</returns>
    /// <exception cref="ArgumentException">The key would point outside the root folder.</exception>
    private string ResolvePath(string key)
    {
        var path = Path.GetFullPath(Path.Combine(_rootPath, key));
        var root = Path.EndsInDirectorySeparator(_rootPath) ? _rootPath : _rootPath + Path.DirectorySeparatorChar;

        if (!path.StartsWith(root, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("The storage key points outside the storage folder.", nameof(key));
        }

        return path;
    }
}
