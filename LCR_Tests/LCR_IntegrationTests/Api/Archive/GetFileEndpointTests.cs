using System.Net;
using System.Net.Http.Json;
using LCR_Application.Common.Files;
using LCR_Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LCR_IntegrationTests.Api.Archive;

/// <summary>GET api/archive/{id}</summary>
public sealed class GetFileEndpointTests : IAsyncDisposable
{
    private const string Owner = "user-1";

    private readonly ApiFactory _factory = new();
    private readonly IStoredFileStore<FileDocument> _documents;
    private readonly IStoredFileStore<FileImage> _images;

    public GetFileEndpointTests()
    {
        _documents = _factory.Fake<IStoredFileStore<FileDocument>>();
        _images = _factory.Fake<IStoredFileStore<FileImage>>();
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public ValueTask DisposeAsync() => _factory.DisposeAsync();

    private void GivenDocument(Guid id, string ownerId, byte[] bytes)
    {
        var dto = new StoredFileDto(id, StoredFileKind.Document, "Resume", "", "resume.pdf", "application/pdf", bytes.Length, DateTime.UtcNow, null);
        _documents.FindAsync(id, Arg.Any<CancellationToken>()).Returns(new StoredFileRecord(dto, ownerId));
        _documents.OpenContentAsync(id, Arg.Any<CancellationToken>()).Returns(_ => new MemoryStream(bytes));
    }

    [Fact]
    public async Task Owner_downloads_the_bytes_as_an_attachment()
    {
        var id = Guid.NewGuid();
        GivenDocument(id, Owner, [1, 2, 3, 4]);

        var response = await _factory.CreateClientAs(Owner).GetAsync($"/api/archive/{id}", Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal([1, 2, 3, 4], await response.Content.ReadAsByteArrayAsync(Ct));
        Assert.Equal("application/pdf", response.Content.Headers.ContentType!.MediaType);
        Assert.Equal(4, response.Content.Headers.ContentLength);
        Assert.Equal("resume.pdf", response.Content.Headers.ContentDisposition!.FileNameStar ?? response.Content.Headers.ContentDisposition.FileName);
        Assert.Equal("attachment", response.Content.Headers.ContentDisposition.DispositionType);
        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
    }

    [Fact]
    public async Task Image_ids_are_found_in_the_image_table()
    {
        var id = Guid.NewGuid();
        var dto = new StoredFileDto(id, StoredFileKind.Image, "Me", "", "me.png", "image/png", 1, DateTime.UtcNow, null);
        _images.FindAsync(id, Arg.Any<CancellationToken>()).Returns(new StoredFileRecord(dto, Owner));
        _images.OpenContentAsync(id, Arg.Any<CancellationToken>()).Returns(_ => new MemoryStream([7]));

        var response = await _factory.CreateClientAs(Owner).GetAsync($"/api/archive/{id}", Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("image/png", response.Content.Headers.ContentType!.MediaType);
    }

    [Fact]
    public async Task Another_users_file_answers_404()
    {
        var id = Guid.NewGuid();
        GivenDocument(id, Owner, [1]);

        var response = await _factory.CreateClientAs("user-2").GetAsync($"/api/archive/{id}", Ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(Ct);
        Assert.Equal("File.NotFound", problem!.Extensions["code"]!.ToString());
        await _documents.DidNotReceiveWithAnyArgs().OpenContentAsync(default, Ct);
    }

    [Fact]
    public async Task Admins_cannot_read_other_users_files_yet()
    {
        // Owner-only for now (TODO(Leo) in StoredFileAccess). Change this test with that rule.
        var id = Guid.NewGuid();
        GivenDocument(id, Owner, [1]);

        var response = await _factory.CreateClientAs("admin-1", "Admin").GetAsync($"/api/archive/{id}", Ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Without_a_token_it_answers_401()
    {
        var response = await _factory.CreateClient().GetAsync($"/api/archive/{Guid.NewGuid()}", Ct);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task A_token_signed_with_another_key_answers_401()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new("Bearer", "eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJ1c2VyLTEifQ.c2lnbmF0dXJl");

        var response = await client.GetAsync($"/api/archive/{Guid.NewGuid()}", Ct);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task An_id_that_is_not_a_guid_does_not_match_the_route()
    {
        var response = await _factory.CreateClientAs(Owner).GetAsync("/api/archive/not-a-guid", Ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
