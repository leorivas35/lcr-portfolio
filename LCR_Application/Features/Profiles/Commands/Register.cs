using FluentValidation;
using LCR_Application.Common.Messaging;
using LCR_Application.Common.Results;
using LCR_Application.Common.Security;
using LCR_Application.Features.Profiles.Rules;

namespace LCR_Application.Features.Profiles.Commands;

/// <summary>Creates a user account and the profile it owns.</summary>
public static class Register
{
    public const int EmailMaxLength = 256;
    public const int PasswordMinLength = 8;
    public const int PasswordMaxLength = 128;

    public sealed record Command(string Email, string Password, string Name) : ICommand<Response>;

    public sealed record Response(string UserId, Guid ProfileId, string Email);

    internal sealed class Validator : AbstractValidator<Command>
    {
        public Validator(ProfileRules rules)
        {
            RuleFor(c => c.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(EmailMaxLength);

            // Identity enforces its own rules too (digit, upper case, ...); these fail fast.
            RuleFor(c => c.Password)
                .NotEmpty()
                .MinimumLength(PasswordMinLength)
                .MaximumLength(PasswordMaxLength);

            RuleFor(c => c.Name)
                .NotEmpty()
                .MaximumLength(CreateProfile.NameMaxLength);

            this.AddProfileRules(rules, c => new ProfileRuleInput(c.Name));
        }
    }

    internal sealed class Handler(IIdentityService identity) : ICommandHandler<Command, Response>
    {
        public async Task<Result<Response>> HandleAsync(Command command, CancellationToken cancellationToken = default)
        {
            var email = command.Email.Trim();
            var result = await identity.RegisterAsync(email, command.Password, command.Name.Trim(), cancellationToken);

            return result.IsSuccess
                ? new Response(result.Value.UserId, result.Value.ProfileId, email)
                : result.Error;
        }
    }
}
