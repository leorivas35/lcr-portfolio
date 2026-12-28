using LCR_API.Features.Archive;
using LCR_Application.Common.Files;
using LCR_Application.Common.Results;
using LCR_Application.Common.Security;
using LCR_Application.Features.FileDocuments;
using LCR_Application.Features.FileImages;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LCR_UnitTests.Api.Archive;

/// <summary>ArchiveController.GetFile: GET api/archive/{id}.</summary>
public sealed class GetFileTests
{
    private readonly ISender _sender = Substitute.For<ISender>();
    private readonly ArchiveController _controller;

    public GetFileTests()
    {
        _controller = ControllerTestContext.Prepare(new ArchiveController(_sender));
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Result<FileDownload> NotFound(Guid id) => Result.Failure<FileDownload>(StoredFileErrors.NotFound(id));

    [Fact]
    public async Task Returns_a_document_as_a_streamed_attachment()
    {
        var id = Guid.NewGuid();
        var content = new MemoryStream([1, 2, 3]);
        _sender.Send(new GetFileDocumentContent.Query(id), Arg.Any<CancellationToken>())
            .Returns(Result.Success(new FileDownload(content, "application/pdf", "resume.pdf", 3)));

        var result = await _controller.GetFile(id, Ct);

        var file = Assert.IsType<FileStreamResult>(result);
        Assert.Same(content, file.FileStream);
        Assert.Equal("application/pdf", file.ContentType);
        Assert.Equal("resume.pdf", file.FileDownloadName);
        Assert.Equal(3, _controller.Response.ContentLength);
        Assert.Equal("nosniff", _controller.Response.Headers.XContentTypeOptions);
        await _sender.DidNotReceive().Send(Arg.Any<GetFileImageContent.Query>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Falls_back_to_images_when_the_id_is_not_a_document()
    {
        var id = Guid.NewGuid();
        _sender.Send(Arg.Any<GetFileDocumentContent.Query>(), Arg.Any<CancellationToken>()).Returns(NotFound(id));
        _sender.Send(new GetFileImageContent.Query(id), Arg.Any<CancellationToken>())
            .Returns(Result.Success(new FileDownload(new MemoryStream([9]), "image/png", "me.png", 1)));

        var result = await _controller.GetFile(id, Ct);

        Assert.Equal("image/png", Assert.IsType<FileStreamResult>(result).ContentType);
    }

    [Fact]
    public async Task Answers_404_when_neither_table_has_the_file()
    {
        var id = Guid.NewGuid();
        _sender.Send(Arg.Any<GetFileDocumentContent.Query>(), Arg.Any<CancellationToken>()).Returns(NotFound(id));
        _sender.Send(Arg.Any<GetFileImageContent.Query>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<FileDownload>(StoredFileErrors.NotFound(id)));

        var result = await _controller.GetFile(id, Ct);

        var problem = ControllerTestContext.Problem(result);
        Assert.Equal(404, problem.Status);
        Assert.Equal("File.NotFound", problem.Extensions["code"]);
    }

    [Fact]
    public async Task Does_not_try_images_after_a_non_404_error()
    {
        _sender.Send(Arg.Any<GetFileDocumentContent.Query>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<FileDownload>(SecurityErrors.NotSignedIn));

        var result = await _controller.GetFile(Guid.NewGuid(), Ct);

        Assert.Equal(401, ControllerTestContext.Problem(result).Status);
        await _sender.DidNotReceive().Send(Arg.Any<GetFileImageContent.Query>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Leaves_the_length_unset_when_it_is_unknown()
    {
        _sender.Send(Arg.Any<GetFileDocumentContent.Query>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(new FileDownload(Stream.Null, "audio/mpeg", "song.mp3", null)));

        await _controller.GetFile(Guid.NewGuid(), Ct);

        Assert.Null(_controller.Response.ContentLength);
    }
}
