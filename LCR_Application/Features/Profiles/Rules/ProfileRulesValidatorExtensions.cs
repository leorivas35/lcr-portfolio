using FluentValidation;
using FluentValidation.Results;

namespace LCR_Application.Features.Profiles.Rules;

internal static class ProfileRulesValidatorExtensions
{
    /// <summary>
    /// Adds the configured profile rules to a command's validator, so a broken rule is reported
    /// like any other validation error. The validator must then be run with <c>ValidateAsync</c>.
    /// </summary>
    public static void AddProfileRules<TCommand>(
        this AbstractValidator<TCommand> validator,
        ProfileRules rules,
        Func<TCommand, ProfileRuleInput> toInput)
    {
        validator.RuleFor(c => c).CustomAsync(async (command, context, cancellationToken) =>
        {
            foreach (var error in await rules.CheckAsync(toInput(command), cancellationToken))
            {
                context.AddFailure(new ValidationFailure(error.PropertyName, error.Message));
            }
        });
    }
}
