using LCR_Domain.Common;

namespace LCR_Domain.Entities;

public class Profile : BaseEntity
{
    public string? Name { get; set; }

    public string? Description { get; set; }

    public ICollection<AddressHistory> AddressHistories { get; set; } = [];

    public ICollection<FileDocument> Documents { get; set; } = [];

    public ICollection<FileImage> Images { get; set; } = [];
}
