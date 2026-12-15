using LCR_Application.Common.Files;
using LCR_Application.Common.Security;
using LCR_Domain.Entities;
using Microsoft.Extensions.Options;

namespace LCR_Application.Features.FileDocuments;

/// <summary>Changes the name and description of a FileDocument and optionally replaces its bytes. Owner only.</summary>
public static class UpdateFileDocument
{
    public sealed record Command(Guid Id, string Name, string? Description, FileUpload? File) : IUpdateStoredFile;

    internal sealed class Validator(IOptions<FileUploadOptions> options) : UpdateStoredFileValidator<Command>(options);

    internal sealed class Handler(
        IStoredFileStore<FileDocument> store,
        ICurrentUser currentUser,
        IOptions<FileUploadOptions> options)
        : UpdateStoredFileHandler<Command, FileDocument>(store, currentUser, options);
}
