using FluentValidation;
using LCR_Application.Features.Profiles.Commands;
using LCR_Application.Features.Profiles.Rules;
using Microsoft.Extensions.Options;
using RulesEngine.Exceptions;
using RulesEngine.Models;

namespace LCR_UnitTests.Application;

/// <summary>
/// The rule engine and its wiring, with rules made for the test. The rules in appsettings.json
/// are covered by the integration tests (<c>ProfileRulesConfigurationTests</c>).
/// </summary>
public sealed class ProfileRulesTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Every_broken_rule_is_reported_on_its_own_field()
    {
        var rules = TestProfileRules.Create();

        var errors = await rules.CheckAsync(new ProfileRuleInput("Blocked", "blocked"), Ct);

        Assert.Equal([("Name", "Name is blocked."), ("Description", "Description repeats the name.")], errors.Select(e => (e.PropertyName, e.Message)));
    }

    [Fact]
    public async Task Missing_text_is_empty_so_expressions_do_not_fail_on_null()
    {
        Assert.Empty(await TestProfileRules.Create().CheckAsync(new ProfileRuleInput(null, null), Ct));
    }

    [Fact]
    public async Task A_disabled_rule_is_skipped()
    {
        var options = TestProfileRules.Options();
        foreach (var rule in options.Rules.Values)
        {
            rule.Enabled = false;
        }

        Assert.Empty(await new ProfileRules(Options.Create(options)).CheckAsync(new ProfileRuleInput("Blocked", "Blocked"), Ct));
    }

    [Fact]
    public async Task A_rule_that_throws_is_an_exception_and_not_a_validation_message()
    {
        var rules = new ProfileRules(Options.Create(TestProfileRules.Options("profile.Name.Substring(50) == \"\"")));

        await Assert.ThrowsAsync<RuleException>(() => rules.CheckAsync(new ProfileRuleInput("Leo"), Ct));
    }

    [Fact]
    public async Task Create_update_and_register_all_apply_the_rules()
    {
        var rules = TestProfileRules.Create();

        await AssertNameRejected(new CreateProfile.Validator(rules), new CreateProfile.Command(" blocked ", null));
        await AssertNameRejected(new UpdateProfile.Validator(rules), new UpdateProfile.Command(Guid.NewGuid(), "Blocked", null));
        await AssertNameRejected(new Register.Validator(rules), new Register.Command("leo@example.com", "Passw0rd!", "Blocked"));
    }

    [Fact]
    public void Working_rules_pass_the_start_up_check()
    {
        Assert.True(new ProfileRulesOptionsValidator().Validate(null, TestProfileRules.Options()).Succeeded);
    }

    [Theory]
    [InlineData("profile.Nmae != \"\"")]
    [InlineData("profile.Name ==")]
    [InlineData("")]
    public void An_expression_that_does_not_compile_fails_the_start_up_check(string expression)
    {
        var result = new ProfileRulesOptionsValidator().Validate(null, TestProfileRules.Options(expression));

        Assert.True(result.Failed);
        Assert.Contains("do not compile", result.FailureMessage);
    }

    [Fact]
    public void Rules_without_a_message_or_a_known_field_fail_the_start_up_check()
    {
        var options = new ProfileRulesOptions
        {
            Rules = { ["Incomplete"] = new Rule { Expression = "true", Properties = new() { ["PropertyName"] = "Email" } } },
        };

        var result = new ProfileRulesOptionsValidator().Validate(null, options);

        Assert.Equal(2, result.Failures!.Count());
    }

    [Fact]
    public void An_empty_rule_set_fails_the_start_up_check()
    {
        Assert.True(new ProfileRulesOptionsValidator().Validate(null, new ProfileRulesOptions()).Failed);
    }

    private static async Task AssertNameRejected<TCommand>(IValidator<TCommand> validator, TCommand command)
    {
        var result = await validator.ValidateAsync(command, Ct);

        var error = Assert.Single(result.Errors);
        Assert.Equal("Name", error.PropertyName);
    }
}

/// <summary>A small rule set for tests, independent of appsettings.json.</summary>
internal static class TestProfileRules
{
    public static ProfileRules Create()
    {
        return new ProfileRules(Microsoft.Extensions.Options.Options.Create(Options()));
    }

    public static ProfileRulesOptions Options(string nameExpression = "profile.Name.ToLowerInvariant() != \"blocked\"")
    {
        return new ProfileRulesOptions
        {
            Rules =
            {
                ["NameIsNotBlocked"] = CreateRule(nameExpression, "Name is blocked.", "Name"),
                ["DescriptionIsNotTheName"] = CreateRule(
                    "profile.Description == \"\" || profile.Description.ToLowerInvariant() != profile.Name.ToLowerInvariant()",
                    "Description repeats the name.",
                    "Description"),
            },
        };
    }

    private static Rule CreateRule(string expression, string message, string propertyName)
    {
        return new Rule
        {
            Expression = expression,
            ErrorMessage = message,
            Properties = new() { [ProfileRules.PropertyNameKey] = propertyName },
        };
    }
}
