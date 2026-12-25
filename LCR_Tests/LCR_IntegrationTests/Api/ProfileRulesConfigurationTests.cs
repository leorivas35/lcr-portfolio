using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using LCR_Application.Common.Messaging;
using LCR_Application.Common.Persistence;
using LCR_Application.Common.Results;
using LCR_Application.Common.Security;
using LCR_Application.Features.Profiles.Commands;
using LCR_Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace LCR_IntegrationTests.Api;

/// <summary>The "ProfileRules" section of the real appsettings.json, through the real configuration and handlers.</summary>
public sealed class ProfileRulesConfigurationTests : IAsyncDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly IIdentityService _identity;

    public ProfileRulesConfigurationTests()
    {
        _identity = _factory.Fake<IIdentityService>();
        _identity.RegisterAsync(default!, default!, default!, default)
            .ReturnsForAnyArgs(Result.Success(new RegisteredAccount("user-1", Guid.NewGuid())));
        _factory.Fake<IRepository<Profile>>();
        _factory.Fake<IUnitOfWork>();
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public ValueTask DisposeAsync() => _factory.DisposeAsync();

    [Theory]
    [InlineData("Admin", "This name is reserved. Choose another one.")]
    [InlineData(" SUPPORT ", "This name is reserved. Choose another one.")]
    [InlineData("Buy at https://example.com", "The name cannot contain a link.")]
    [InlineData("WWW.example.com", "The name cannot contain a link.")]
    public async Task Register_answers_400_on_the_name_field(string name, string message)
    {
        var response = await RegisterAsync(_factory.CreateClient(), name);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(Ct);
        Assert.Equal(message, Assert.Single(body.GetProperty("errors").GetProperty("Name").EnumerateArray()).GetString());
        await _identity.DidNotReceiveWithAnyArgs().RegisterAsync(default!, default!, default!, Ct);
    }

    [Theory]
    [InlineData("Leo Rivas")]
    [InlineData("Adminah Support-Jones")]
    public async Task Register_accepts_ordinary_names(string name)
    {
        var response = await RegisterAsync(_factory.CreateClient(), name);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    // CreateProfile has no endpoint yet, so its rule is checked through the decorated handler.
    [Theory]
    [InlineData("leo rivas", false)]
    [InlineData("Software engineer", true)]
    [InlineData(null, true)]
    public async Task Create_profile_needs_a_description_that_differs_from_the_name(string? description, bool accepted)
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var handler = scope.ServiceProvider.GetRequiredService<ICommandHandler<CreateProfile.Command, Guid>>();

        var result = await handler.HandleAsync(new CreateProfile.Command("Leo Rivas", description), Ct);

        Assert.Equal(accepted, result.IsSuccess);
        if (!accepted)
        {
            Assert.Equal("Description", Assert.Single(result.Error.ValidationErrors!).PropertyName);
        }
    }

    [Fact]
    public async Task Another_configuration_source_can_turn_one_rule_off()
    {
        await using var factory = _factory.WithWebHostBuilder(b => b.UseSetting("ProfileRules:Rules:NameIsNotReserved:Enabled", "false"));
        var client = factory.CreateClient();

        Assert.Equal(HttpStatusCode.Created, (await RegisterAsync(client, "Admin")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await RegisterAsync(client, "www.example.com")).StatusCode);
    }

    [Fact]
    public void A_broken_expression_stops_the_api_from_starting()
    {
        using var factory = _factory.WithWebHostBuilder(b => b.UseSetting("ProfileRules:Rules:NameHasNoLink:Expression", "profile.Nmae != null"));

        var exception = Assert.Throws<OptionsValidationException>(() => factory.CreateClient());

        Assert.Contains("NameHasNoLink", exception.Message);
    }

    private static Task<HttpResponseMessage> RegisterAsync(HttpClient client, string name)
    {
        return client.PostAsJsonAsync("/api/account/register", new { email = "leo@example.com", password = "Passw0rd!", name }, Ct);
    }
}
