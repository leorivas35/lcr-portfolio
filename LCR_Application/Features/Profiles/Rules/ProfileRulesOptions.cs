using RulesEngine.Models;

namespace LCR_Application.Features.Profiles.Rules;

/// <summary>Business rules for a profile's text, read from the "ProfileRules" configuration section (Options pattern).</summary>
public sealed class ProfileRulesOptions
{
    public const string SectionName = "ProfileRules";

    /// <summary>
    /// Microsoft RulesEngine rules by name. Keyed by name rather than listed, so another configuration
    /// source can override one rule, for example <c>ProfileRules:Rules:NameIsNotReserved:Enabled</c>.
    /// </summary>
    public Dictionary<string, Rule> Rules { get; set; } = [];
}
