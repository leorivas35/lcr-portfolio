using LCR_Application.Common.Files;
using LCR_Application.Common.Security;
using LCR_Domain.Entities;
using Microsoft.Extensions.Options;

namespace LCR_Application.Features.FileImages;

/// <summary>Changes the name and description of a FileImage and optionally replaces its bytes. Owner only.</summary>
public static class UpdateFileImage
{
    public sealed record Command(Guid Id, string Name, string? Description, FileUpload? File) : IUpdateStoredFile;

    internal sealed class Validator(IOptions<FileUploadOptions> options) : UpdateStoredFileValidator<Command>(options);

    internal sealed class Handler(
        IStoredFileStore<FileImage> store,
        ICurrentUser currentUser,
        IOptions<FileUploadOptions> options)
        : UpdateStoredFileHandler<Command, FileImage>(store, currentUser, options);
}
