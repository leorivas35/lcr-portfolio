using LCR_API.Common;
using LCR_Application.Common.Files;
using LCR_Application.Common.Messaging;
using LCR_Application.Common.Results;
using LCR_Application.Features.FileDocuments;
using LCR_Application.Features.FileImages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace LCR_API.Features.Archive;

/// <summary>
/// Stores and retrieves the signed-in user's files (resume, music, PDFs, images, ...).
/// Images go to the FileImages table and every other file to FileDocuments; the client
/// does not need to know which, because the ids are unique across both.
/// </summary>
/// <remarks>
/// TODO(Leo): review access. For now a user can only read and change their own files
/// (see StoredFileAccess in LCR_Application). Files of other users answer 404.
/// </remarks>
[ApiController]
[Route("api/archive")]
[Authorize]
[Produces("application/json")]
public sealed class ArchiveController : ControllerBase
{
    private const string GetFileRouteName = "Archive_GetFile";

    /// <summary>Downloads a file. The body is streamed from the database.</summary>
    /// <param name="id">The file's id, as returned by CreateFile.</param>
    /// <param name="documents">Handler for files in FileDocuments.</param>
    /// <param name="images">Handler for files in FileImages.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <response code="200">The file, as an attachment.</response>
    /// <response code="404">No file with this id belongs to you.</response>
    [HttpGet("{id:guid}", Name = GetFileRouteName)]
    [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK, "application/octet-stream")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetFile(
        Guid id,
        [FromServices] IQueryHandler<GetFileDocumentContent.Query, FileDownload> documents,
        [FromServices] IQueryHandler<GetFileImageContent.Query, FileDownload> images,
        CancellationToken cancellationToken)
    {
        var result = await documents.HandleAsync(new GetFileDocumentContent.Query(id), cancellationToken);
        if (IsNotFound(result))
        {
            result = await images.HandleAsync(new GetFileImageContent.Query(id), cancellationToken);
        }

        if (result.IsFailure)
        {
            return this.ToActionResult(result.Error);
        }

        var download = result.Value;

        // The stream from SQL Server cannot seek, so the length is set by hand.
        if (download.Length is { } length)
        {
            Response.ContentLength = length;
        }

        // The content type comes from the uploader: never let the browser guess a more dangerous one.
        Response.Headers.XContentTypeOptions = "nosniff";

        // FileStreamResult disposes the stream, which also closes the database connection.
        return File(download.Content, download.ContentType, download.FileName);
    }

    /// <summary>Uploads a new file for the signed-in user.</summary>
    /// <param name="request">The file and its name and description.</param>
    /// <param name="documents">Handler that stores non-image files.</param>
    /// <param name="images">Handler that stores images.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <response code="201">The file was stored. Location points to GetFile.</response>
    /// <response code="400">The upload is missing, empty or too large.</response>
    [HttpPost]
    [Consumes("multipart/form-data")]
    [FileUploadLimit]
    [ProducesResponseType(typeof(StoredFileDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<StoredFileDto>> CreateFile(
        [FromForm] CreateFileRequest request,
        [FromServices] ICommandHandler<CreateFileDocument.Command, StoredFileDto> documents,
        [FromServices] ICommandHandler<CreateFileImage.Command, StoredFileDto> images,
        CancellationToken cancellationToken)
    {
        await using var content = request.File.OpenReadStream();
        var upload = ToUpload(request.File, content);
        var name = string.IsNullOrWhiteSpace(request.Name)
            ? Path.GetFileNameWithoutExtension(upload.FileName)
            : request.Name;

        var result = StoredFileKinds.FromContentType(upload.ContentType) == StoredFileKind.Image
            ? await images.HandleAsync(new CreateFileImage.Command(name, request.Description, upload), cancellationToken)
            : await documents.HandleAsync(new CreateFileDocument.Command(name, request.Description, upload), cancellationToken);

        return result.IsSuccess
            ? CreatedAtRoute(GetFileRouteName, new { id = result.Value.Id }, result.Value)
            : this.ToActionResult(result.Error);
    }

    /// <summary>Renames a file, changes its description, and optionally replaces its content.</summary>
    /// <param name="id">The file's id.</param>
    /// <param name="request">The new name and description, and an optional new file.</param>
    /// <param name="documents">Handler for files in FileDocuments.</param>
    /// <param name="images">Handler for files in FileImages.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <response code="200">The updated file metadata.</response>
    /// <response code="404">No file with this id belongs to you.</response>
    [HttpPut("{id:guid}")]
    [Consumes("multipart/form-data")]
    [FileUploadLimit]
    [ProducesResponseType(typeof(StoredFileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<StoredFileDto>> UpdateFile(
        Guid id,
        [FromForm] UpdateFileRequest request,
        [FromServices] ICommandHandler<UpdateFileDocument.Command, StoredFileDto> documents,
        [FromServices] ICommandHandler<UpdateFileImage.Command, StoredFileDto> images,
        CancellationToken cancellationToken)
    {
        await using var content = request.File?.OpenReadStream();
        var upload = request.File is null ? null : ToUpload(request.File, content!);

        // A file keeps its table, so the handlers look it up by id. The handlers only read
        // the upload after finding the file, so the second attempt still gets an unread stream.
        var result = await documents.HandleAsync(new UpdateFileDocument.Command(id, request.Name, request.Description, upload), cancellationToken);
        if (IsNotFound(result))
        {
            result = await images.HandleAsync(new UpdateFileImage.Command(id, request.Name, request.Description, upload), cancellationToken);
        }

        return result.IsSuccess ? Ok(result.Value) : this.ToActionResult(result.Error);
    }

    private static bool IsNotFound(Result result) =>
        result.IsFailure && result.Error.Type == ErrorType.NotFound;

    /// <summary>Wraps an IFormFile, keeping only a well-formed media type.</summary>
    internal static FileUpload ToUpload(IFormFile file, Stream content)
    {
        var contentType = MediaTypeHeaderValue.TryParse(file.ContentType, out var mediaType) && mediaType.MediaType.HasValue
            ? mediaType.MediaType.Value!
            : "application/octet-stream";

        return new FileUpload(content, Path.GetFileName(file.FileName), contentType, file.Length);
    }
}
