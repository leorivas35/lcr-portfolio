using LCR_Application.Common.Files;
using LCR_Application.Common.Persistence;
using LCR_Application.Common.Security;
using LCR_Application.Features.Profiles;
using LCR_Domain.Entities;
using Microsoft.Extensions.Options;

namespace LCR_Application.Features.FileImages;

/// <summary>Uploads a new FileImage for the signed-in user. The logic lives in <see cref="CreateStoredFileHandler{TCommand, TEntity}"/>.</summary>
public static class CreateFileImage
{
    public sealed record Command(string Name, string? Description, FileUpload File) : ICreateStoredFile;

    internal sealed class Validator(IOptions<FileUploadOptions> options) : CreateStoredFileValidator<Command>(options);

    internal sealed class Handler(
        IStoredFileStore<FileImage> store,
        IProfileReadService profiles,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork,
        IOptions<FileUploadOptions> options)
        : CreateStoredFileHandler<Command, FileImage>(store, profiles, currentUser, unitOfWork, options)
    {
        protected override FileImage NewEntity(string name, string description) =>
            new() { Name = name, Description = description };
    }
}
