using LCR_Application.Common.Files;
using LCR_Application.Common.Security;
using LCR_Domain.Entities;

namespace LCR_Application.Features.FileDocuments;

/// <summary>Opens the bytes of a FileDocument for download. Owner only.</summary>
public static class GetFileDocumentContent
{
    public sealed record Query(Guid Id) : IGetStoredFileContent;

    internal sealed class Validator : GetStoredFileContentValidator<Query>;

    internal sealed class Handler(IStoredFileStore<FileDocument> store, ICurrentUser currentUser)
        : GetStoredFileContentHandler<Query, FileDocument>(store, currentUser);
}
