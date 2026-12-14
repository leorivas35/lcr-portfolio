using LCR_Application.Common.Files;
using LCR_Application.Common.Persistence;
using LCR_Application.Common.Security;
using LCR_Application.Features.Profiles;
using LCR_Domain.Entities;
using Microsoft.Extensions.Options;

namespace LCR_Application.Features.FileDocuments;

/// <summary>Uploads a new FileDocument for the signed-in user. The logic lives in <see cref="CreateStoredFileHandler{TCommand, TEntity}"/>.</summary>
public static class CreateFileDocument
{
    public sealed record Command(string Name, string? Description, FileUpload File) : ICreateStoredFile;

    internal sealed class Validator(IOptions<FileUploadOptions> options) : CreateStoredFileValidator<Command>(options);

    internal sealed class Handler(
        IStoredFileStore<FileDocument> store,
        IProfileReadService profiles,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork,
        IOptions<FileUploadOptions> options)
        : CreateStoredFileHandler<Command, FileDocument>(store, profiles, currentUser, unitOfWork, options)
    {
        protected override FileDocument NewEntity(string name, string description) =>
            new() { Name = name, Description = description };
    }
}
