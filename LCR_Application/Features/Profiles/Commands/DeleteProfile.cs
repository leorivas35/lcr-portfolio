using FluentValidation;
using LCR_Application.Common.Messaging;
using LCR_Application.Common.Persistence;
using LCR_Application.Common.Results;
using LCR_Domain.Entities;

namespace LCR_Application.Features.Profiles.Commands;

/// <summary>
/// Deletes a profile. What happens to its address history, documents and images
/// depends on the cascade rules configured in Infrastructure.
/// </summary>
public static class DeleteProfile
{
    public sealed record Command(Guid Id) : ICommand;

    internal sealed class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(c => c.Id)
                .NotEmpty();
        }
    }

    internal sealed class Handler(IRepository<Profile> profiles, IUnitOfWork unitOfWork)
        : ICommandHandler<Command>
    {
        public async Task<Result> HandleAsync(Command command, CancellationToken cancellationToken = default)
        {
            var profile = await profiles.GetByIdAsync(command.Id, cancellationToken);
            if (profile is null)
            {
                return Error.NotFound("Profile.NotFound", $"Profile '{command.Id}' was not found.");
            }

            profiles.Remove(profile);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
