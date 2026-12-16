using LCR_API.Features.Archive;
using LCR_Application.Common.Files;
using LCR_Application.Common.Messaging;
using LCR_Application.Common.Results;
using LCR_Application.Features.FileDocuments;
using LCR_Application.Features.FileImages;
using Microsoft.AspNetCore.Mvc;

namespace LCR_UnitTests.Api.Archive;

/// <summary>ArchiveController.UpdateFile: PUT api/archive/{id} (multipart/form-data).</summary>
public sealed class UpdateFileTests
{
    private readonly ICommandHandler<UpdateFileDocument.Command, StoredFileDto> _documents =
        Substitute.For<ICommandHandler<UpdateFileDocument.Command, StoredFileDto>>();

    private readonly ICommandHandler<UpdateFileImage.Command, StoredFileDto> _images =
        Substitute.For<ICommandHandler<UpdateFileImage.Command, StoredFileDto>>();

    private readonly ArchiveController _controller = ControllerTestContext.Create<ArchiveController>();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static StoredFileDto Dto(Guid id, StoredFileKind kind) =>
        new(id, kind, "Renamed", "", "x", "x/y", 1, DateTime.UtcNow, DateTime.UtcNow);

    private static Result<StoredFileDto> NotFound(Guid id) => Result.Failure<StoredFileDto>(StoredFileErrors.NotFound(id));

    [Fact]
    public async Task Renames_a_document_and_answers_200_with_the_new_metadata()
    {
        var id = Guid.NewGuid();
        var dto = Dto(id, StoredFileKind.Document);
        _documents.HandleAsync(Arg.Any<UpdateFileDocument.Command>(), Arg.Any<CancellationToken>()).Returns(Result.Success(dto));

        var result = await _controller.UpdateFile(id, new UpdateFileRequest { Name = "Renamed", Description = "notes" }, _documents, _images, Ct);

        Assert.Same(dto, Assert.IsType<OkObjectResult>(result.Result).Value);
        await _documents.Received(1).HandleAsync(
            Arg.Is<UpdateFileDocument.Command>(c => c.Id == id && c.Name == "Renamed" && c.Description == "notes" && c.File == null),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Passes_a_new_file_to_the_handler()
    {
        var id = Guid.NewGuid();
        _documents.HandleAsync(Arg.Any<UpdateFileDocument.Command>(), Arg.Any<CancellationToken>()).Returns(Result.Success(Dto(id, StoredFileKind.Document)));
        var request = new UpdateFileRequest { Name = "CV", File = CreateFileTests.FormFile("cv.docx", "application/msword") };

        await _controller.UpdateFile(id, request, _documents, _images, Ct);

        await _documents.Received(1).HandleAsync(
            Arg.Is<UpdateFileDocument.Command>(c => c.File != null && c.File.FileName == "cv.docx" && c.File.ContentType == "application/msword"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Falls_back_to_images_when_the_id_is_not_a_document()
    {
        var id = Guid.NewGuid();
        _documents.HandleAsync(Arg.Any<UpdateFileDocument.Command>(), Arg.Any<CancellationToken>()).Returns(NotFound(id));
        _images.HandleAsync(Arg.Any<UpdateFileImage.Command>(), Arg.Any<CancellationToken>()).Returns(Result.Success(Dto(id, StoredFileKind.Image)));

        var result = await _controller.UpdateFile(id, new UpdateFileRequest { Name = "Me" }, _documents, _images, Ct);

        var dto = Assert.IsType<StoredFileDto>(Assert.IsType<OkObjectResult>(result.Result).Value);
        Assert.Equal(StoredFileKind.Image, dto.Kind);
    }

    [Fact]
    public async Task Answers_404_for_an_unknown_or_foreign_file()
    {
        var id = Guid.NewGuid();
        _documents.HandleAsync(Arg.Any<UpdateFileDocument.Command>(), Arg.Any<CancellationToken>()).Returns(NotFound(id));
        _images.HandleAsync(Arg.Any<UpdateFileImage.Command>(), Arg.Any<CancellationToken>()).Returns(NotFound(id));

        var result = await _controller.UpdateFile(id, new UpdateFileRequest { Name = "x" }, _documents, _images, Ct);

        Assert.Equal(404, ControllerTestContext.Problem(result).Status);
    }

    [Fact]
    public async Task Answers_400_when_validation_fails()
    {
        _documents.HandleAsync(Arg.Any<UpdateFileDocument.Command>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<StoredFileDto>(Error.Validation("Name", "'Name' must not be empty.")));

        var result = await _controller.UpdateFile(Guid.NewGuid(), new UpdateFileRequest { Name = "" }, _documents, _images, Ct);

        var problem = Assert.IsType<ValidationProblemDetails>(ControllerTestContext.Problem(result));
        Assert.Contains("Name", problem.Errors.Keys);
        await _images.DidNotReceiveWithAnyArgs().HandleAsync(default!, Ct);
    }
}
