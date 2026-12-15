using LCR_API.Features.Archive;
using LCR_Application.Common.Files;
using LCR_Application.Common.Messaging;
using LCR_Application.Common.Results;
using LCR_Application.Common.Security;
using LCR_Application.Features.FileDocuments;
using LCR_Application.Features.FileImages;
using Microsoft.AspNetCore.Mvc;

namespace LCR_UnitTests.Api.Archive;

/// <summary>ArchiveController.GetFile: GET api/archive/{id}.</summary>
public sealed class GetFileTests
{
    private readonly IQueryHandler<GetFileDocumentContent.Query, FileDownload> _documents =
        Substitute.For<IQueryHandler<GetFileDocumentContent.Query, FileDownload>>();

    private readonly IQueryHandler<GetFileImageContent.Query, FileDownload> _images =
        Substitute.For<IQueryHandler<GetFileImageContent.Query, FileDownload>>();

    private readonly ArchiveController _controller = ControllerTestContext.Create<ArchiveController>();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Result<FileDownload> NotFound(Guid id) => Result.Failure<FileDownload>(StoredFileErrors.NotFound(id));

    [Fact]
    public async Task Returns_a_document_as_a_streamed_attachment()
    {
        var id = Guid.NewGuid();
        var content = new MemoryStream([1, 2, 3]);
        _documents.HandleAsync(new GetFileDocumentContent.Query(id), Arg.Any<CancellationToken>())
            .Returns(Result.Success(new FileDownload(content, "application/pdf", "resume.pdf", 3)));

        var result = await _controller.GetFile(id, _documents, _images, Ct);

        var file = Assert.IsType<FileStreamResult>(result);
        Assert.Same(content, file.FileStream);
        Assert.Equal("application/pdf", file.ContentType);
        Assert.Equal("resume.pdf", file.FileDownloadName);
        Assert.Equal(3, _controller.Response.ContentLength);
        Assert.Equal("nosniff", _controller.Response.Headers.XContentTypeOptions);
        await _images.DidNotReceiveWithAnyArgs().HandleAsync(default!, Ct);
    }

    [Fact]
    public async Task Falls_back_to_images_when_the_id_is_not_a_document()
    {
        var id = Guid.NewGuid();
        _documents.HandleAsync(Arg.Any<GetFileDocumentContent.Query>(), Arg.Any<CancellationToken>()).Returns(NotFound(id));
        _images.HandleAsync(new GetFileImageContent.Query(id), Arg.Any<CancellationToken>())
            .Returns(Result.Success(new FileDownload(new MemoryStream([9]), "image/png", "me.png", 1)));

        var result = await _controller.GetFile(id, _documents, _images, Ct);

        Assert.Equal("image/png", Assert.IsType<FileStreamResult>(result).ContentType);
    }

    [Fact]
    public async Task Answers_404_when_neither_table_has_the_file()
    {
        var id = Guid.NewGuid();
        _documents.HandleAsync(Arg.Any<GetFileDocumentContent.Query>(), Arg.Any<CancellationToken>()).Returns(NotFound(id));
        _images.HandleAsync(Arg.Any<GetFileImageContent.Query>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<FileDownload>(StoredFileErrors.NotFound(id)));

        var result = await _controller.GetFile(id, _documents, _images, Ct);

        var problem = ControllerTestContext.Problem(result);
        Assert.Equal(404, problem.Status);
        Assert.Equal("File.NotFound", problem.Extensions["code"]);
    }

    [Fact]
    public async Task Does_not_try_images_after_a_non_404_error()
    {
        _documents.HandleAsync(Arg.Any<GetFileDocumentContent.Query>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<FileDownload>(SecurityErrors.NotSignedIn));

        var result = await _controller.GetFile(Guid.NewGuid(), _documents, _images, Ct);

        Assert.Equal(401, ControllerTestContext.Problem(result).Status);
        await _images.DidNotReceiveWithAnyArgs().HandleAsync(default!, Ct);
    }

    [Fact]
    public async Task Leaves_the_length_unset_when_it_is_unknown()
    {
        _documents.HandleAsync(Arg.Any<GetFileDocumentContent.Query>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(new FileDownload(Stream.Null, "audio/mpeg", "song.mp3", null)));

        await _controller.GetFile(Guid.NewGuid(), _documents, _images, Ct);

        Assert.Null(_controller.Response.ContentLength);
    }
}
