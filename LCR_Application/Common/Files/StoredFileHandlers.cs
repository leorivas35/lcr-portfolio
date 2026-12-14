using FluentValidation;
using LCR_Application.Common.Messaging;
using LCR_Application.Common.Persistence;
using LCR_Application.Common.Results;
using LCR_Application.Common.Security;
using LCR_Application.Features.Profiles;
using LCR_Domain.Common;
using Microsoft.Extensions.Options;

namespace LCR_Application.Common.Files;

/// <summary>Shape of a "create file" command, so one handler serves every file entity.</summary>
public interface ICreateStoredFile : ICommand<StoredFileDto>
{
    string Name { get; }

    string? Description { get; }

    FileUpload File { get; }
}

/// <summary>Shape of an "update file" command.</summary>
public interface IUpdateStoredFile : ICommand<StoredFileDto>
{
    Guid Id { get; }

    string Name { get; }

    string? Description { get; }

    /// <summary>The new bytes, or null to keep the current ones.</summary>
    FileUpload? File { get; }
}

/// <summary>Shape of a "download file" query.</summary>
public interface IGetStoredFileContent : IQuery<FileDownload>
{
    Guid Id { get; }
}

/// <summary>Errors shared by the file handlers.</summary>
public static class StoredFileErrors
{
    /// <summary>Also returned when the file belongs to someone else, so ids of other users' files are not revealed.</summary>
    public static Error NotFound(Guid id) => Error.NotFound("File.NotFound", $"File '{id}' was not found.");

    public static readonly Error NoProfile =
        Error.NotFound("Profile.NotFound", "Your account has no profile to attach files to.");

    public static Error TooLarge(long maxBytes) =>
        Error.Validation("File", $"The file is larger than {maxBytes} bytes.");
}

internal abstract class CreateStoredFileValidator<TCommand> : AbstractValidator<TCommand>
    where TCommand : ICreateStoredFile
{
    protected CreateStoredFileValidator(IOptions<FileUploadOptions> options)
    {
        StoredFileRules.NameAndDescription(this, c => c.Name, c => c.Description);

        RuleFor(c => c.File)
            .NotNull()
            .SetValidator(new FileUploadValidator(options));
    }
}

internal abstract class UpdateStoredFileValidator<TCommand> : AbstractValidator<TCommand>
    where TCommand : IUpdateStoredFile
{
    protected UpdateStoredFileValidator(IOptions<FileUploadOptions> options)
    {
        RuleFor(c => c.Id).NotEmpty();

        StoredFileRules.NameAndDescription(this, c => c.Name, c => c.Description);

        RuleFor(c => c.File!)
            .SetValidator(new FileUploadValidator(options))
            .When(c => c.File is not null);
    }
}

internal abstract class GetStoredFileContentValidator<TQuery> : AbstractValidator<TQuery>
    where TQuery : IGetStoredFileContent
{
    protected GetStoredFileContentValidator()
    {
        RuleFor(q => q.Id).NotEmpty();
    }
}

/// <summary>Saves an uploaded file under the signed-in user's profile.</summary>
internal abstract class CreateStoredFileHandler<TCommand, TEntity>(
    IStoredFileStore<TEntity> store,
    IProfileReadService profiles,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork,
    IOptions<FileUploadOptions> options)
    : ICommandHandler<TCommand, StoredFileDto>
    where TCommand : ICreateStoredFile
    where TEntity : StoredFileEntity
{
    /// <summary>Creates the entity. A factory method, because <c>required</c> members rule out a <c>new()</c> constraint.</summary>
    protected abstract TEntity NewEntity(string name, string description);

    public async Task<Result<StoredFileDto>> HandleAsync(TCommand command, CancellationToken cancellationToken = default)
    {
        if (currentUser.UserId is not { } userId)
        {
            return SecurityErrors.NotSignedIn;
        }

        var profileId = await profiles.GetIdByOwnerAsync(userId, cancellationToken);
        if (profileId is null)
        {
            return StoredFileErrors.NoProfile;
        }

        var maxBytes = options.Value.MaxFileSizeBytes;
        var content = await StoredFileContent.ReadAsync(command.File.Content, maxBytes, cancellationToken);
        if (content is null)
        {
            return StoredFileErrors.TooLarge(maxBytes);
        }

        var file = NewEntity(command.Name.Trim(), command.Description?.Trim() ?? string.Empty);
        file.OriginalName = Path.GetFileName(command.File.FileName);
        file.ContentType = command.File.ContentType;
        file.Content = content;
        file.FileSize = content.LongLength;

        store.Add(file, profileId.Value);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return StoredFileMapper.ToDto(file, store.Kind);
    }
}

/// <summary>Renames a file, changes its description, and optionally replaces its bytes.</summary>
internal abstract class UpdateStoredFileHandler<TCommand, TEntity>(
    IStoredFileStore<TEntity> store,
    ICurrentUser currentUser,
    IOptions<FileUploadOptions> options)
    : ICommandHandler<TCommand, StoredFileDto>
    where TCommand : IUpdateStoredFile
    where TEntity : StoredFileEntity
{
    public async Task<Result<StoredFileDto>> HandleAsync(TCommand command, CancellationToken cancellationToken = default)
    {
        if (!currentUser.IsAuthenticated)
        {
            return SecurityErrors.NotSignedIn;
        }

        var existing = await store.FindAsync(command.Id, cancellationToken);
        if (existing is null || !StoredFileAccess.CanAccess(currentUser, existing.OwnerId))
        {
            return StoredFileErrors.NotFound(command.Id);
        }

        var changes = new StoredFileChanges(command.Name.Trim(), command.Description?.Trim() ?? string.Empty);

        if (command.File is { } upload)
        {
            var maxBytes = options.Value.MaxFileSizeBytes;
            var content = await StoredFileContent.ReadAsync(upload.Content, maxBytes, cancellationToken);
            if (content is null)
            {
                return StoredFileErrors.TooLarge(maxBytes);
            }

            changes = changes with
            {
                OriginalName = Path.GetFileName(upload.FileName),
                ContentType = upload.ContentType,
                Content = content,
            };
        }

        var updated = await store.UpdateAsync(command.Id, changes, cancellationToken)
            ? await store.FindAsync(command.Id, cancellationToken)
            : null;

        return updated is null ? StoredFileErrors.NotFound(command.Id) : updated.File;
    }
}

/// <summary>Opens a file's bytes for download, for its owner only.</summary>
internal abstract class GetStoredFileContentHandler<TQuery, TEntity>(
    IStoredFileStore<TEntity> store,
    ICurrentUser currentUser)
    : IQueryHandler<TQuery, FileDownload>
    where TQuery : IGetStoredFileContent
    where TEntity : StoredFileEntity
{
    public async Task<Result<FileDownload>> HandleAsync(TQuery query, CancellationToken cancellationToken = default)
    {
        if (!currentUser.IsAuthenticated)
        {
            return SecurityErrors.NotSignedIn;
        }

        var record = await store.FindAsync(query.Id, cancellationToken);
        if (record is null || !StoredFileAccess.CanAccess(currentUser, record.OwnerId))
        {
            return StoredFileErrors.NotFound(query.Id);
        }

        var content = await store.OpenContentAsync(query.Id, cancellationToken);
        if (content is null)
        {
            return StoredFileErrors.NotFound(query.Id);
        }

        var file = record.File;
        return new FileDownload(content, file.ContentType, file.OriginalName ?? file.Name, file.FileSize);
    }
}

/// <summary>Reads an upload into memory, refusing more than the configured limit.</summary>
internal static class StoredFileContent
{
    /// <returns>The bytes, or null when the stream holds more than <paramref name="maxBytes"/> (the client's Length can lie).</returns>
    public static async Task<byte[]?> ReadAsync(Stream source, long maxBytes, CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        var chunk = new byte[81920];
        int read;

        while ((read = await source.ReadAsync(chunk, cancellationToken)) > 0)
        {
            if (buffer.Length + read > maxBytes)
            {
                return null;
            }

            buffer.Write(chunk, 0, read);
        }

        return buffer.ToArray();
    }
}
