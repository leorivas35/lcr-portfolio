using LCR_Application.Common.Files;
using LCR_Application.Common.Security;
using LCR_Domain.Entities;

namespace LCR_Application.Features.FileImages;

/// <summary>Opens the bytes of a FileImage for download. Owner only.</summary>
public static class GetFileImageContent
{
    public sealed record Query(Guid Id) : IGetStoredFileContent;

    internal sealed class Validator : GetStoredFileContentValidator<Query>;

    internal sealed class Handler(IStoredFileStore<FileImage> store, ICurrentUser currentUser)
        : GetStoredFileContentHandler<Query, FileImage>(store, currentUser);
}
