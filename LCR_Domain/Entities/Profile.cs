using LCR_Domain.Common;

namespace LCR_Domain.Entities;

public class Profile : BaseEntity
{
    /// <summary>Longest owner id, in characters: the size ASP.NET Core Identity uses for user ids.</summary>
    public const int OwnerIdMaxLength = 450;

    /// <summary>
    /// Id of the user account that owns this profile (AspNetUsers.Id), or null for a profile
    /// no account owns yet. Kept as a plain string so Domain does not depend on Identity.
    /// </summary>
    public string? OwnerId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public ICollection<AddressHistory> AddressHistories { get; set; } = [];

    public ICollection<FileDocument> Documents { get; set; } = [];

    public ICollection<FileImage> Images { get; set; } = [];
}
