using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using LCR_Application.Common.Files;
using LCR_Domain.Entities;

namespace LCR_IntegrationTests.Api.Archive;

/// <summary>PUT api/archive/{id} (multipart/form-data)</summary>
public sealed class UpdateFileEndpointTests : IAsyncDisposable
{
    private const string Owner = "user-1";

    private readonly ApiFactory _factory = new();
    private readonly IStoredFileStore<FileDocument> _documents;
    private readonly IStoredFileStore<FileImage> _images;
    private readonly Guid _id = Guid.NewGuid();

    public UpdateFileEndpointTests()
    {
        _documents = _factory.Fake<IStoredFileStore<FileDocument>>();
        _images = _factory.Fake<IStoredFileStore<FileImage>>();

        var dto = new StoredFileDto(_id, StoredFileKind.Document, "Renamed", "", "resume.pdf", "application/pdf", 3, DateTime.UtcNow, DateTime.UtcNow);
        _documents.FindAsync(_id, Arg.Any<CancellationToken>()).Returns(new StoredFileRecord(dto, Owner));
        _documents.UpdateAsync(_id, Arg.Any<StoredFileChanges>(), Arg.Any<CancellationToken>()).Returns(true);
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public ValueTask DisposeAsync() => _factory.DisposeAsync();

    private static MultipartFormDataContent Form(string? name, byte[]? bytes = null)
    {
        var form = new MultipartFormDataContent();
        if (name is not null)
        {
            form.Add(new StringContent(name), "Name");
        }

        if (bytes is not null)
        {
            var file = new ByteArrayContent(bytes);
            file.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
            form.Add(file, "File", "resume-v2.pdf");
        }

        return form;
    }

    [Fact]
    public async Task Owner_renames_the_file_and_gets_200()
    {
        var response = await _factory.CreateClientAs(Owner).PutAsync($"/api/archive/{_id}", Form("Renamed"), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Renamed", (await response.Content.ReadFromJsonAsync<JsonElement>(Ct)).GetProperty("name").GetString());
        await _documents.Received(1).UpdateAsync(_id, Arg.Is<StoredFileChanges>(c => c.Name == "Renamed" && c.Content == null), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Owner_replaces_the_bytes()
    {
        var response = await _factory.CreateClientAs(Owner).PutAsync($"/api/archive/{_id}", Form("Resume", [5, 6]), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await _documents.Received(1).UpdateAsync(
            _id,
            Arg.Is<StoredFileChanges>(c => c.Content!.Length == 2 && c.OriginalName == "resume-v2.pdf" && c.ContentType == "application/pdf"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Another_user_gets_404_and_nothing_changes()
    {
        var response = await _factory.CreateClientAs("user-2").PutAsync($"/api/archive/{_id}", Form("Hacked"), Ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        await _documents.DidNotReceiveWithAnyArgs().UpdateAsync(default, default!, Ct);
        await _images.DidNotReceiveWithAnyArgs().UpdateAsync(default, default!, Ct);
    }

    [Fact]
    public async Task A_missing_name_answers_400()
    {
        var form = Form(null);
        form.Add(new StringContent("Only a description"), "Description");

        var response = await _factory.CreateClientAs(Owner).PutAsync($"/api/archive/{_id}", form, Ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("\"Name\"", await response.Content.ReadAsStringAsync(Ct));
        await _documents.DidNotReceiveWithAnyArgs().UpdateAsync(default, default!, Ct);
    }

    [Fact]
    public async Task Without_a_token_it_answers_401()
    {
        var response = await _factory.CreateClient().PutAsync($"/api/archive/{_id}", Form("x"), Ct);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
