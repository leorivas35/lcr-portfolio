using FluentValidation;
using LCR_Application.Common.Messaging;
using LCR_Application.Common.Results;
using LCR_Application.Common.Security;

namespace LCR_Application.Features.Profiles.Queries;

/// <summary>
/// Reads the postal address of a profile's owner, for the owner or an admin.
/// The address is stored on the user account (AspNetUsers.Address_* columns).
/// </summary>
public static class GetProfileAddress
{
    public sealed record Query(Guid ProfileId) : IQuery<AddressDto>;

    /// <summary>The address as the client sees it.</summary>
    public sealed record AddressDto(string Street, string City, string? State, string? PostalCode, string Country);

    internal sealed class Validator : AbstractValidator<Query>
    {
        public Validator()
        {
            RuleFor(q => q.ProfileId).NotEmpty();
        }
    }

    internal sealed class Handler(IProfileReadService profiles, ICurrentUser currentUser)
        : IQueryHandler<Query, AddressDto>
    {
        public async Task<Result<AddressDto>> HandleAsync(Query query, CancellationToken cancellationToken = default)
        {
            var access = await ProfileAccess.CheckReadAsync(profiles, currentUser, query.ProfileId, cancellationToken);
            if (access.IsFailure)
            {
                return access.Error;
            }

            var address = access.Value.OwnerId is { } ownerId
                ? await profiles.GetOwnerAddressAsync(ownerId, cancellationToken)
                : null;

            return address is null
                ? Error.NotFound("Address.NotFound", $"Profile '{query.ProfileId}' has no address.")
                : address;
        }
    }
}
