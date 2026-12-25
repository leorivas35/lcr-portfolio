using FluentValidation;
using LCR_Application.Common.Messaging;
using LCR_Application.Common.Persistence;
using LCR_Application.Common.Results;
using LCR_Application.Features.Profiles.Rules;
using LCR_Domain.Entities;

namespace LCR_Application.Features.Profiles.Commands;

/// <summary>Creates a profile and returns its id.</summary>
public static class CreateProfile
{
    // Keep these in step with the column sizes in Infrastructure's ProfileConfiguration.
    public const int NameMaxLength = 200;
    public const int DescriptionMaxLength = 2000;

    public sealed record Command(string Name, string? Description) : ICommand<Guid>;

    internal sealed class Validator : AbstractValidator<Command>
    {
        public Validator(ProfileRules rules)
        {
            RuleFor(c => c.Name)
                .NotEmpty()
                .MaximumLength(NameMaxLength);

            RuleFor(c => c.Description)
                .MaximumLength(DescriptionMaxLength);

            this.AddProfileRules(rules, c => new ProfileRuleInput(c.Name, c.Description));
        }
    }

    internal sealed class Handler(IRepository<Profile> profiles, IUnitOfWork unitOfWork)
        : ICommandHandler<Command, Guid>
    {
        public async Task<Result<Guid>> HandleAsync(Command command, CancellationToken cancellationToken = default)
        {
            var profile = new Profile
            {
                Name = command.Name.Trim(),
                Description = string.IsNullOrWhiteSpace(command.Description) ? null : command.Description.Trim(),
            };

            profiles.Add(profile);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return profile.Id;
        }
    }
}
