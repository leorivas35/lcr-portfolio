using FluentValidation;
using LCR_Domain.Common;
using Microsoft.Extensions.Options;

namespace LCR_Application.Common.Files;

/// <summary>Rules for an uploaded file: a name, a content type, and a size within the configured limit.</summary>
/// <remarks>Takes the options (not a plain number) because the assembly scan registers it in DI too.</remarks>
internal sealed class FileUploadValidator : AbstractValidator<FileUpload>
{
    public FileUploadValidator(IOptions<FileUploadOptions> options)
    {
        var maxFileSizeBytes = options.Value.MaxFileSizeBytes;

        RuleFor(f => f.FileName)
            .NotEmpty()
            .MaximumLength(StoredFileEntity.OriginalNameMaxLength);

        RuleFor(f => f.ContentType)
            .NotEmpty()
            .MaximumLength(StoredFileEntity.ContentTypeMaxLength);

        RuleFor(f => f.Length)
            .GreaterThan(0).WithMessage("The file is empty.")
            .LessThanOrEqualTo(maxFileSizeBytes).WithMessage($"The file is larger than {maxFileSizeBytes} bytes.");
    }
}

/// <summary>Name and description rules shared by create and update.</summary>
internal static class StoredFileRules
{
    public static void NameAndDescription<T>(AbstractValidator<T> validator, Func<T, string> name, Func<T, string?> description)
    {
        validator.RuleFor(c => name(c))
            .NotEmpty()
            .MaximumLength(StoredFileEntity.NameMaxLength)
            .OverridePropertyName("Name");

        validator.RuleFor(c => description(c))
            .MaximumLength(StoredFileEntity.DescriptionMaxLength)
            .OverridePropertyName("Description");
    }
}
