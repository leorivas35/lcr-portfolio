using FluentValidation;
using LCR_Application.Common.Messaging;
using LCR_Application.Common.Persistence;
using LCR_Application.Common.Results;
using LCR_Application.Features.Profiles.Rules;
using LCR_Domain.Entities;

namespace LCR_Application.Features.Profiles.Commands;

/// <summary>Replaces the name and description of an existing profile.</summary>
public static class UpdateProfile
{
    public sealed record Command(Guid Id, string Name, string? Description) : ICommand;

    internal sealed class Validator : AbstractValidator<Command>
    {
        public Validator(ProfileRules rules)
        {
            RuleFor(c => c.Id)
                .NotEmpty();

            RuleFor(c => c.Name)
                .NotEmpty()
                .MaximumLength(CreateProfile.NameMaxLength);

            RuleFor(c => c.Description)
                .MaximumLength(CreateProfile.DescriptionMaxLength);

            this.AddProfileRules(rules, c => new ProfileRuleInput(c.Name, c.Description));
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

            profile.Name = command.Name.Trim();
            profile.Description = string.IsNullOrWhiteSpace(command.Description) ? null : command.Description.Trim();

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
