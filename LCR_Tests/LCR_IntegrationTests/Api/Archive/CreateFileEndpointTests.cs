using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using LCR_Application.Common.Files;
using LCR_Application.Common.Persistence;
using LCR_Application.Features.Profiles;
using LCR_Domain.Entities;

namespace LCR_IntegrationTests.Api.Archive;

/// <summary>POST api/archive (multipart/form-data)</summary>
public sealed class CreateFileEndpointTests : IAsyncDisposable
{
    private const string Owner = "user-1";

    private readonly ApiFactory _factory = new();
    private readonly IStoredFileStore<FileDocument> _documents;
    private readonly IStoredFileStore<FileImage> _images;
    private readonly IProfileReadService _profiles;
    private readonly IUnitOfWork _unitOfWork;
    private readonly Guid _profileId = Guid.NewGuid();

    public CreateFileEndpointTests()
    {
        _documents = _factory.Fake<IStoredFileStore<FileDocument>>();
        _images = _factory.Fake<IStoredFileStore<FileImage>>();
        _profiles = _factory.Fake<IProfileReadService>();
        _unitOfWork = _factory.Fake<IUnitOfWork>();

        _documents.Kind.Returns(StoredFileKind.Document);
        _images.Kind.Returns(StoredFileKind.Image);
        _profiles.GetIdByOwnerAsync(Owner, Arg.Any<CancellationToken>()).Returns(_profileId);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public ValueTask DisposeAsync() => _factory.DisposeAsync();

    private static MultipartFormDataContent Form(string fileName, string contentType, byte[] bytes, string? name = null)
    {
        var file = new ByteArrayContent(bytes);
        file.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        var form = new MultipartFormDataContent { { file, "File", fileName } };
        if (name is not null)
        {
            form.Add(new StringContent(name), "Name");
        }

        return form;
    }

    [Fact]
    public async Task Stores_a_document_under_the_callers_profile_and_answers_201()
    {
        var response = await _factory.CreateClientAs(Owner).PostAsync("/api/archive", Form("resume.pdf", "application/pdf", [1, 2, 3], "My resume"), Ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(Ct);
        Assert.Equal("Document", body.GetProperty("kind").GetString());
        Assert.Equal("My resume", body.GetProperty("name").GetString());
        Assert.Equal(3, body.GetProperty("fileSize").GetInt64());
        Assert.Equal($"/api/archive/{body.GetProperty("id").GetGuid()}", response.Headers.Location!.AbsolutePath);

        _documents.Received(1).Add(Arg.Is<FileDocument>(f => f.Content.Length == 3 && f.OriginalName == "resume.pdf"), _profileId);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Stores_an_image_in_the_image_table()
    {
        var response = await _factory.CreateClientAs(Owner).PostAsync("/api/archive", Form("me.png", "image/png", [9]), Ct);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Image", (await response.Content.ReadFromJsonAsync<JsonElement>(Ct)).GetProperty("kind").GetString());
        _images.Received(1).Add(Arg.Any<FileImage>(), _profileId);
        _documents.DidNotReceiveWithAnyArgs().Add(default!, default);
    }

    [Fact]
    public async Task A_request_without_a_file_answers_400()
    {
        var form = new MultipartFormDataContent { { new StringContent("No file"), "Name" } };

        var response = await _factory.CreateClientAs(Owner).PostAsync("/api/archive", form, Ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("File", await response.Content.ReadAsStringAsync(Ct));
    }

    [Fact]
    public async Task An_empty_file_answers_400()
    {
        var response = await _factory.CreateClientAs(Owner).PostAsync("/api/archive", Form("empty.txt", "text/plain", []), Ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(Ct);
    }

    [Fact]
    public async Task A_user_without_a_profile_answers_404()
    {
        var response = await _factory.CreateClientAs("user-without-profile").PostAsync("/api/archive", Form("a.pdf", "application/pdf", [1]), Ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Without_a_token_it_answers_401()
    {
        var response = await _factory.CreateClient().PostAsync("/api/archive", Form("a.pdf", "application/pdf", [1]), Ct);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
