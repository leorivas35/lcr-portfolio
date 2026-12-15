﻿using LCR_Application.Common.Files;
using LCR_Application.Common.Persistence;
using LCR_Application.Common.Results;
using LCR_Application.Common.Security;
using LCR_Application.Features.FileDocuments;
using LCR_Application.Features.FileImages;
using LCR_Application.Features.Profiles;
using LCR_Domain.Entities;
using Microsoft.Extensions.Options;

namespace LCR_UnitTests.Application;

public sealed class StoredFileHandlerTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private const string Owner = "user-1";
    private const string Stranger = "user-2";

    private static readonly IOptions<FileUploadOptions> s_limits = Options.Create(new FileUploadOptions { MaxFileSizeBytes = 1024 });

    private readonly IStoredFileStore<FileDocument> _documents = Substitute.For<IStoredFileStore<FileDocument>>();
    private readonly IStoredFileStore<FileImage> _images = Substitute.For<IStoredFileStore<FileImage>>();
    private readonly IProfileReadService _profiles = Substitute.For<IProfileReadService>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();

    public StoredFileHandlerTests()
    {
        _documents.Kind.Returns(StoredFileKind.Document);
        _images.Kind.Returns(StoredFileKind.Image);
    }

    private static FileUpload Upload(byte[] bytes, string name = "resume.pdf", string type = "application/pdf") =>
        new(new MemoryStream(bytes), name, type, bytes.Length);

    private static StoredFileRecord Record(Guid id, string? ownerId) => new(
        new StoredFileDto(id, StoredFileKind.Document, "Resume", "", "resume.pdf", "application/pdf", 3, DateTime.UtcNow, null),
        ownerId);

    [Fact]
    public async Task Create_stores_the_bytes_under_the_callers_profile()
    {
        var profileId = Guid.NewGuid();
        _profiles.GetIdByOwnerAsync(Owner, Arg.Any<CancellationToken>()).Returns(profileId);
        var handler = new CreateFileDocument.Handler(_documents, _profiles, new FakeCurrentUser(Owner), _unitOfWork, s_limits);

        var result = await handler.HandleAsync(new CreateFileDocument.Command(" Resume ", null, Upload([1, 2, 3], "C:\\temp\\resume.pdf")), Ct);

        Assert.True(result.IsSuccess);
        Assert.Equal("Resume", result.Value.Name);
        Assert.Equal(StoredFileKind.Document, result.Value.Kind);
        Assert.Equal(3, result.Value.FileSize);
        _documents.Received(1).Add(
            Arg.Is<FileDocument>(f => f.Content.SequenceEqual(new byte[] { 1, 2, 3 }) && f.ContentType == "application/pdf" && f.Description == ""),
            profileId);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Create_image_reports_the_image_kind()
    {
        _profiles.GetIdByOwnerAsync(Owner, Arg.Any<CancellationToken>()).Returns(Guid.NewGuid());
        var handler = new CreateFileImage.Handler(_images, _profiles, new FakeCurrentUser(Owner), _unitOfWork, s_limits);

        var result = await handler.HandleAsync(new CreateFileImage.Command("Me", "Headshot", Upload([9], "me.png", "image/png")), Ct);

        Assert.Equal(StoredFileKind.Image, result.Value.Kind);
    }

    [Fact]
    public async Task Create_without_a_signed_in_user_is_unauthorized()
    {
        var handler = new CreateFileDocument.Handler(_documents, _profiles, FakeCurrentUser.Anonymous, _unitOfWork, s_limits);

        var result = await handler.HandleAsync(new CreateFileDocument.Command("x", null, Upload([1])), Ct);

        Assert.Equal(ErrorType.Unauthorized, result.Error.Type);
    }

    [Fact]
    public async Task Create_for_a_user_without_a_profile_is_not_found()
    {
        _profiles.GetIdByOwnerAsync(Owner, Arg.Any<CancellationToken>()).Returns((Guid?)null);
        var handler = new CreateFileDocument.Handler(_documents, _profiles, new FakeCurrentUser(Owner), _unitOfWork, s_limits);

        var result = await handler.HandleAsync(new CreateFileDocument.Command("x", null, Upload([1])), Ct);

        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        _documents.DidNotReceiveWithAnyArgs().Add(default!, default);
    }

    [Fact]
    public async Task Create_refuses_a_stream_longer_than_the_limit_even_if_the_client_lies_about_its_length()
    {
        _profiles.GetIdByOwnerAsync(Owner, Arg.Any<CancellationToken>()).Returns(Guid.NewGuid());
        var handler = new CreateFileDocument.Handler(_documents, _profiles, new FakeCurrentUser(Owner), _unitOfWork, s_limits);
        var lying = new FileUpload(new MemoryStream(new byte[2048]), "big.bin", "application/octet-stream", 10);

        var result = await handler.HandleAsync(new CreateFileDocument.Command("big", null, lying), Ct);

        Assert.Equal(ErrorType.Validation, result.Error.Type);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(Ct);
    }

    [Fact]
    public async Task Get_returns_the_stream_to_the_owner()
    {
        var id = Guid.NewGuid();
        var stream = new MemoryStream([1, 2, 3]);
        _documents.FindAsync(id, Arg.Any<CancellationToken>()).Returns(Record(id, Owner));
        _documents.OpenContentAsync(id, Arg.Any<CancellationToken>()).Returns(stream);
        var handler = new GetFileDocumentContent.Handler(_documents, new FakeCurrentUser(Owner));

        var result = await handler.HandleAsync(new GetFileDocumentContent.Query(id), Ct);

        Assert.True(result.IsSuccess);
        Assert.Same(stream, result.Value.Content);
        Assert.Equal("application/pdf", result.Value.ContentType);
        Assert.Equal("resume.pdf", result.Value.FileName);
        Assert.Equal(3, result.Value.Length);
    }

    [Theory]
    [InlineData(Stranger, new string[0])]
    // Files are owner-only for now: not even an admin can read them (TODO(Leo) in StoredFileAccess).
    [InlineData(Stranger, new[] { Roles.Admin })]
    public async Task Get_hides_other_users_files(string userId, string[] roles)
    {
        var id = Guid.NewGuid();
        _documents.FindAsync(id, Arg.Any<CancellationToken>()).Returns(Record(id, Owner));
        var handler = new GetFileDocumentContent.Handler(_documents, new FakeCurrentUser(userId, roles));

        var result = await handler.HandleAsync(new GetFileDocumentContent.Query(id), Ct);

        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        await _documents.DidNotReceiveWithAnyArgs().OpenContentAsync(default, Ct);
    }

    [Fact]
    public async Task Update_of_another_users_file_is_not_found_and_changes_nothing()
    {
        var id = Guid.NewGuid();
        _documents.FindAsync(id, Arg.Any<CancellationToken>()).Returns(Record(id, Owner));
        var handler = new UpdateFileDocument.Handler(_documents, new FakeCurrentUser(Stranger), s_limits);

        var result = await handler.HandleAsync(new UpdateFileDocument.Command(id, "New", null, null), Ct);

        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        await _documents.DidNotReceiveWithAnyArgs().UpdateAsync(default, default!, Ct);
    }

    [Fact]
    public async Task Update_with_a_new_file_replaces_the_bytes()
    {
        var id = Guid.NewGuid();
        _documents.FindAsync(id, Arg.Any<CancellationToken>()).Returns(Record(id, Owner));
        _documents.UpdateAsync(id, Arg.Any<StoredFileChanges>(), Arg.Any<CancellationToken>()).Returns(true);
        var handler = new UpdateFileDocument.Handler(_documents, new FakeCurrentUser(Owner), s_limits);

        var result = await handler.HandleAsync(new UpdateFileDocument.Command(id, "Resume 2026", "Updated", Upload([7, 7], "cv.docx", "application/msword")), Ct);

        Assert.True(result.IsSuccess);
        await _documents.Received(1).UpdateAsync(
            id,
            Arg.Is<StoredFileChanges>(c => c.Name == "Resume 2026" && c.Content!.Length == 2 && c.OriginalName == "cv.docx" && c.ContentType == "application/msword"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Update_without_a_file_keeps_the_bytes()
    {
        var id = Guid.NewGuid();
        _documents.FindAsync(id, Arg.Any<CancellationToken>()).Returns(Record(id, Owner));
        _documents.UpdateAsync(id, Arg.Any<StoredFileChanges>(), Arg.Any<CancellationToken>()).Returns(true);
        var handler = new UpdateFileDocument.Handler(_documents, new FakeCurrentUser(Owner), s_limits);

        await handler.HandleAsync(new UpdateFileDocument.Command(id, "Renamed", null, null), Ct);

        await _documents.Received(1).UpdateAsync(id, Arg.Is<StoredFileChanges>(c => c.Content == null), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("image/png", StoredFileKind.Image)]
    [InlineData("IMAGE/JPEG", StoredFileKind.Image)]
    [InlineData("application/pdf", StoredFileKind.Document)]
    [InlineData("audio/mpeg", StoredFileKind.Document)]
    [InlineData(null, StoredFileKind.Document)]
    public void Content_type_decides_the_table(string? contentType, StoredFileKind expected)
    {
        Assert.Equal(expected, StoredFileKinds.FromContentType(contentType));
    }
}
