using LCR_Application.Common.Files;
using LCR_Application.Features.FileDocuments;
using LCR_Application.Features.Profiles.Commands;
using Microsoft.Extensions.Options;

namespace LCR_UnitTests.Application;

public sealed class ValidatorTests
{
    private static readonly IOptions<FileUploadOptions> s_limits = Options.Create(new FileUploadOptions { MaxFileSizeBytes = 100 });

    [Fact]
    public void Create_file_needs_a_name_and_a_file_within_the_limit()
    {
        var validator = new CreateFileDocument.Validator(s_limits);
        var command = new CreateFileDocument.Command("", null, new FileUpload(Stream.Null, "a.pdf", "application/pdf", 101));

        var result = validator.Validate(command);

        Assert.Contains(result.Errors, e => e.PropertyName == "Name");
        Assert.Contains(result.Errors, e => e.PropertyName == "File.Length");
    }

    [Fact]
    public void Create_file_accepts_a_valid_upload()
    {
        var validator = new CreateFileDocument.Validator(s_limits);
        var command = new CreateFileDocument.Command("Song", "Demo", new FileUpload(Stream.Null, "song.mp3", "audio/mpeg", 50));

        Assert.True(validator.Validate(command).IsValid);
    }

    [Fact]
    public void Update_file_does_not_need_a_new_file()
    {
        var validator = new UpdateFileDocument.Validator(s_limits);

        Assert.True(validator.Validate(new UpdateFileDocument.Command(Guid.NewGuid(), "Name", null, null)).IsValid);
    }

    [Theory]
    [InlineData("not-an-email", "Passw0rd!", "Leo", "Email")]
    [InlineData("leo@example.com", "short", "Leo", "Password")]
    [InlineData("leo@example.com", "Passw0rd!", "", "Name")]
    public async Task Register_rejects_bad_fields(string email, string password, string name, string property)
    {
        var result = await new Register.Validator(TestProfileRules.Create()).ValidateAsync(
            new Register.Command(email, password, name),
            TestContext.Current.CancellationToken);

        Assert.Contains(result.Errors, e => e.PropertyName == property);
    }

    [Fact]
    public async Task Register_accepts_valid_fields()
    {
        var result = await new Register.Validator(TestProfileRules.Create()).ValidateAsync(
            new Register.Command("leo@example.com", "Passw0rd!", "Leo"),
            TestContext.Current.CancellationToken);

        Assert.True(result.IsValid);
    }
}
