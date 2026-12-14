using System.ComponentModel.DataAnnotations;

namespace LCR_Application.Common.Files;

/// <summary>Upload limits, read from the "FileUpload" configuration section (Options pattern).</summary>
public sealed class FileUploadOptions
{
    public const string SectionName = "FileUpload";

    /// <summary>Largest file accepted, in bytes. Default 50 MB.</summary>
    [Range(1, 2L * 1024 * 1024 * 1024)]
    public long MaxFileSizeBytes { get; set; } = 50L * 1024 * 1024;
}
