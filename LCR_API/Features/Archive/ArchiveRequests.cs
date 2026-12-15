using System.ComponentModel.DataAnnotations;
using LCR_Domain.Common;

namespace LCR_API.Features.Archive;

/// <summary>Form fields for uploading a new file (multipart/form-data).</summary>
public sealed class CreateFileRequest
{
    /// <summary>The file to store: resume, PDF, music, image, ...</summary>
    [Required]
    public IFormFile File { get; set; } = null!;

    /// <summary>Display name. Defaults to the file name without its extension.</summary>
    [StringLength(StoredFileEntity.NameMaxLength)]
    public string? Name { get; set; }

    /// <summary>Optional notes about the file.</summary>
    [StringLength(StoredFileEntity.DescriptionMaxLength)]
    public string? Description { get; set; }
}

/// <summary>Form fields for changing a file (multipart/form-data).</summary>
public sealed class UpdateFileRequest
{
    /// <summary>The new display name.</summary>
    [Required]
    [StringLength(StoredFileEntity.NameMaxLength)]
    public string Name { get; set; } = string.Empty;

    /// <summary>The new notes. Empty clears them.</summary>
    [StringLength(StoredFileEntity.DescriptionMaxLength)]
    public string? Description { get; set; }

    /// <summary>New content for the file. Leave it out to keep the current bytes.</summary>
    public IFormFile? File { get; set; }
}
