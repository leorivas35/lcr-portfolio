namespace LCR_Domain.Common;

/// <summary>
/// Base type for every entity that holds an uploaded file (resume, music, PDF, image, ...).
/// The bytes are stored in the database together with their metadata.
/// </summary>
/// <remarks>
/// <see cref="Entities.FileDocument"/> and <see cref="Entities.FileImage"/> share this shape,
/// so they keep one definition of the columns. Like <see cref="BaseEntity"/>, this class is
/// not mapped by itself: each derived entity gets its own table.
/// </remarks>
public abstract class StoredFileEntity : BaseEntity
{
    /// <summary>Longest display name, in characters.</summary>
    public const int NameMaxLength = 200;

    /// <summary>Longest description, in characters.</summary>
    public const int DescriptionMaxLength = 2000;

    /// <summary>The longest file name Windows accepts.</summary>
    public const int OriginalNameMaxLength = 260;

    /// <summary>Longest MIME type, in characters (RFC 6838 allows 127 + "/" + 127).</summary>
    public const int ContentTypeMaxLength = 255;

    /// <summary>Display name chosen by the user.</summary>
    public required string Name { get; set; }

    /// <summary>Free text about the file. Empty when the user gave none.</summary>
    public required string Description { get; set; }

    /// <summary>The file name the client uploaded, such as "resume.pdf".</summary>
    public string? OriginalName { get; set; }

    /// <summary>Size of <see cref="Content"/>, in bytes.</summary>
    public long? FileSize { get; set; }

    /// <summary>MIME type sent back on download, such as "application/pdf" or "audio/mpeg".</summary>
    public string ContentType { get; set; } = "application/octet-stream";

    /// <summary>
    /// The file's bytes (varbinary(max) in SQL Server). Read paths should not load it:
    /// they project metadata only, and downloads stream it from the database.
    /// </summary>
    public byte[] Content { get; set; } = [];
}
