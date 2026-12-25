using Microsoft.Extensions.Options;
using RulesEngine.Exceptions;

namespace LCR_Application.Features.Profiles.Rules;

/// <summary>Compiles the configured rules at start-up, so a typo in an expression stops the API instead of a request.</summary>
internal sealed class ProfileRulesOptionsValidator : IValidateOptions<ProfileRulesOptions>
{
    private static readonly string[] s_propertyNames = [nameof(ProfileRuleInput.Name), nameof(ProfileRuleInput.Description)];

    public ValidateOptionsResult Validate(string? name, ProfileRulesOptions options)
    {
        if (options.Rules.Count == 0)
        {
            return ValidateOptionsResult.Fail($"{ProfileRulesOptions.SectionName}:Rules has no rules. To turn a rule off, set its Enabled to false.");
        }

        var failures = new List<string>();
        foreach (var (ruleName, rule) in options.Rules)
        {
            if (string.IsNullOrWhiteSpace(rule.ErrorMessage))
            {
                failures.Add($"Profile rule '{ruleName}' needs an ErrorMessage.");
            }

            if (rule.Properties?.GetValueOrDefault(ProfileRules.PropertyNameKey) is not string property || !s_propertyNames.Contains(property))
            {
                failures.Add($"Profile rule '{ruleName}' needs Properties:{ProfileRules.PropertyNameKey} set to one of: {string.Join(", ", s_propertyNames)}.");
            }
        }

        if (failures.Count > 0)
        {
            return ValidateOptionsResult.Fail(failures);
        }

        try
        {
            // The engine compiles on first use. Nothing here is asynchronous, so this does not block a thread.
            new ProfileRules(Options.Create(options)).CheckAsync(new ProfileRuleInput("Name", "Description")).GetAwaiter().GetResult();
        }
        catch (Exception ex) when (ex is RuleException or RuleValidationException)
        {
            return ValidateOptionsResult.Fail($"The profile rules do not compile. {ex.Message}");
        }

        return ValidateOptionsResult.Success;
    }
}
