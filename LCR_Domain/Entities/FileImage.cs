using LCR_Domain.Common;

namespace LCR_Domain.Entities;

public class FileImage : BaseEntity
{
    public required string Name { get; set; }

    public required string Description { get; set; }

    public string? OriginalName { get; set; }

    public long? FileSize { get; set; }
}
