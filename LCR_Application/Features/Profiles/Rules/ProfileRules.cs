using LCR_Application.Common.Results;
using Microsoft.Extensions.Options;
using RulesEngine.Models;

namespace LCR_Application.Features.Profiles.Rules;

/// <summary>
/// What the rule expressions see as <c>profile</c>. Text is trimmed and never null, so expressions need no null checks.
/// </summary>
internal sealed record ProfileRuleInput
{
    public ProfileRuleInput(string? name, string? description = null)
    {
        Name = name?.Trim() ?? string.Empty;
        Description = description?.Trim() ?? string.Empty;
    }

    public string Name { get; }

    public string Description { get; }
}

/// <summary>
/// Checks a profile against the configured rules with Microsoft RulesEngine.
/// Register it as a singleton: the engine caches the compiled expressions.
/// </summary>
internal sealed class ProfileRules
{
    /// <summary>The key in a rule's <c>Properties</c> that names the field its error belongs to.</summary>
    public const string PropertyNameKey = "PropertyName";

    private const string WorkflowName = "Profile";
    private const string InputName = "profile";

    private readonly RulesEngine.RulesEngine _engine;

    public ProfileRules(IOptions<ProfileRulesOptions> options)
    {
        var rules = options.Value.Rules;
        foreach (var (name, rule) in rules)
        {
            rule.RuleName = name;
        }

        var settings = new ReSettings
        {
            // By default a broken expression counts as a failed rule and its exception text becomes
            // the error message, which would reach the client. Throw instead.
            EnableExceptionAsErrorMessage = false,
            // These rules only answer yes or no; configuration must not start actions.
            AutoExecuteActions = false,
        };

        _engine = new RulesEngine.RulesEngine([new Workflow { WorkflowName = WorkflowName, Rules = [.. rules.Values] }], settings);
    }

    /// <summary>Returns one error for each enabled rule the profile breaks.</summary>
    public async Task<IReadOnlyList<ValidationError>> CheckAsync(ProfileRuleInput profile, CancellationToken cancellationToken = default)
    {
        var results = await _engine.ExecuteAllRulesAsync(WorkflowName, [new RuleParameter(InputName, profile)], cancellationToken);

        return
        [
            .. results
                .Where(r => !r.IsSuccess)
                .Select(r => new ValidationError((string)r.Rule.Properties[PropertyNameKey], r.Rule.ErrorMessage)),
        ];
    }
}
