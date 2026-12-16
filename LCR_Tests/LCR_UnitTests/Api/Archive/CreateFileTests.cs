using LCR_API.Features.Archive;
using LCR_Application.Common.Files;
using LCR_Application.Common.Messaging;
using LCR_Application.Common.Results;
using LCR_Application.Features.FileDocuments;
using LCR_Application.Features.FileImages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LCR_UnitTests.Api.Archive;

/// <summary>ArchiveController.CreateFile: POST api/archive (multipart/form-data).</summary>
public sealed class CreateFileTests
{
    private readonly ICommandHandler<CreateFileDocument.Command, StoredFileDto> _documents =
        Substitute.For<ICommandHandler<CreateFileDocument.Command, StoredFileDto>>();

    private readonly ICommandHandler<CreateFileImage.Command, StoredFileDto> _images =
        Substitute.For<ICommandHandler<CreateFileImage.Command, StoredFileDto>>();

    private readonly ArchiveController _controller = ControllerTestContext.Create<ArchiveController>();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    internal static FormFile FormFile(string fileName, string contentType, int size = 3)
    {
        return new FormFile(new MemoryStream(new byte[size]), 0, size, "File", fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = contentType,
        };
    }

    private static StoredFileDto Dto(StoredFileKind kind, string name) =>
        new(Guid.NewGuid(), kind, name, "", name, "x/y", 3, DateTime.UtcNow, null);

    [Fact]
    public async Task Stores_a_pdf_as_a_document_and_answers_201_pointing_at_GetFile()
    {
        var dto = Dto(StoredFileKind.Document, "My resume");
        _documents.HandleAsync(Arg.Any<CreateFileDocument.Command>(), Arg.Any<CancellationToken>()).Returns(Result.Success(dto));
        var request = new CreateFileRequest { File = FormFile("resume.pdf", "application/pdf"), Name = "My resume", Description = "2026" };

        var result = await _controller.CreateFile(request, _documents, _images, Ct);

        var created = Assert.IsType<CreatedAtRouteResult>(result.Result);
        Assert.Equal(201, created.StatusCode);
        Assert.Equal("Archive_GetFile", created.RouteName);
        Assert.Equal(dto.Id, created.RouteValues!["id"]);
        Assert.Same(dto, created.Value);
        await _documents.Received(1).HandleAsync(
            Arg.Is<CreateFileDocument.Command>(c => c.Name == "My resume" && c.Description == "2026" && c.File.FileName == "resume.pdf" && c.File.ContentType == "application/pdf"),
            Arg.Any<CancellationToken>());
        await _images.DidNotReceiveWithAnyArgs().HandleAsync(default!, Ct);
    }

    [Fact]
    public async Task Stores_an_image_in_the_image_table()
    {
        _images.HandleAsync(Arg.Any<CreateFileImage.Command>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(Dto(StoredFileKind.Image, "me")));

        await _controller.CreateFile(new CreateFileRequest { File = FormFile("me.jpg", "image/jpeg") }, _documents, _images, Ct);

        await _images.Received(1).HandleAsync(Arg.Any<CreateFileImage.Command>(), Arg.Any<CancellationToken>());
        await _documents.DidNotReceiveWithAnyArgs().HandleAsync(default!, Ct);
    }

    [Fact]
    public async Task Uses_the_file_name_when_no_name_is_given()
    {
        _documents.HandleAsync(Arg.Any<CreateFileDocument.Command>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(Dto(StoredFileKind.Document, "song")));

        await _controller.CreateFile(new CreateFileRequest { File = FormFile("song.mp3", "audio/mpeg"), Name = " " }, _documents, _images, Ct);

        await _documents.Received(1).HandleAsync(Arg.Is<CreateFileDocument.Command>(c => c.Name == "song"), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Answers_400_with_field_errors_when_validation_fails()
    {
        _documents.HandleAsync(Arg.Any<CreateFileDocument.Command>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<StoredFileDto>(StoredFileErrors.TooLarge(10)));

        var result = await _controller.CreateFile(new CreateFileRequest { File = FormFile("big.zip", "application/zip") }, _documents, _images, Ct);

        var problem = Assert.IsType<ValidationProblemDetails>(ControllerTestContext.Problem(result));
        Assert.Equal(400, problem.Status);
        Assert.Contains("File", problem.Errors.Keys);
    }

    [Fact]
    public async Task Answers_404_when_the_user_has_no_profile()
    {
        _documents.HandleAsync(Arg.Any<CreateFileDocument.Command>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<StoredFileDto>(StoredFileErrors.NoProfile));

        var result = await _controller.CreateFile(new CreateFileRequest { File = FormFile("cv.pdf", "application/pdf") }, _documents, _images, Ct);

        Assert.Equal(404, ControllerTestContext.Problem(result).Status);
    }

    [Fact]
    public void Upload_keeps_only_the_media_type()
    {
        var upload = ArchiveController.ToUpload(FormFile("resume.pdf", "application/pdf; charset=binary"), Stream.Null);

        Assert.Equal("resume.pdf", upload.FileName);
        Assert.Equal("application/pdf", upload.ContentType);
        Assert.Equal(3, upload.Length);
    }

    [Fact]
    public void Upload_with_a_malformed_content_type_becomes_octet_stream()
    {
        var upload = ArchiveController.ToUpload(FormFile("song.mp3", "not a media type"), Stream.Null);

        Assert.Equal("application/octet-stream", upload.ContentType);
    }
}
