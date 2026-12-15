using LCR_API.Features.Archive;
using Microsoft.AspNetCore.Http;

namespace LCR_UnitTests.Api;

public sealed class ArchiveControllerTests
{
    private static FormFile FormFile(string fileName, string contentType)
    {
        var bytes = new byte[] { 1, 2, 3 };
        return new FormFile(new MemoryStream(bytes), 0, bytes.Length, "File", fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = contentType,
        };
    }

    [Fact]
    public void Upload_keeps_only_the_file_name_and_the_media_type()
    {
        var file = FormFile("..\\..\\secret\\resume.pdf", "application/pdf; charset=binary");

        var upload = ArchiveController.ToUpload(file, Stream.Null);

        Assert.Equal("resume.pdf", Path.GetFileName(upload.FileName.Replace('\\', '/')));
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
