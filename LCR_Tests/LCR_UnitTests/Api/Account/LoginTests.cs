using LCR_API.Features.Account;
using LCR_Application.Common.Messaging;
using LCR_Application.Common.Results;
using LCR_Application.Common.Security;
using LCR_Application.Features.Profiles.Commands;
using Microsoft.AspNetCore.Mvc;

namespace LCR_UnitTests.Api.Account;

/// <summary>AccountController.Login: POST api/account/login.</summary>
public sealed class LoginTests
{
    private readonly ICommandHandler<Login.Command, Login.Response> _handler =
        Substitute.For<ICommandHandler<Login.Command, Login.Response>>();

    private readonly AccountController _controller = ControllerTestContext.Create<AccountController>();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Answers_200_with_the_token()
    {
        var response = new Login.Response("jwt", "Bearer", DateTime.UtcNow.AddHours(1), "user-1", "leo@example.com", []);
        _handler.HandleAsync(new Login.Command("leo@example.com", "Passw0rd!"), Arg.Any<CancellationToken>()).Returns(Result.Success(response));

        var result = await _controller.Login(new LoginRequest { Email = "leo@example.com", Password = "Passw0rd!" }, _handler, Ct);

        Assert.Same(response, Assert.IsType<OkObjectResult>(result.Result).Value);
    }

    [Theory]
    [InlineData("Auth.InvalidCredentials")]
    [InlineData("Auth.LockedOut")]
    public async Task Answers_401_for_wrong_credentials_or_a_locked_account(string code)
    {
        var error = code == "Auth.LockedOut" ? SecurityErrors.LockedOut : SecurityErrors.InvalidCredentials;
        _handler.HandleAsync(Arg.Any<Login.Command>(), Arg.Any<CancellationToken>()).Returns(Result.Failure<Login.Response>(error));

        var result = await _controller.Login(new LoginRequest { Email = "leo@example.com", Password = "wrong" }, _handler, Ct);

        var problem = ControllerTestContext.Problem(result);
        Assert.Equal(401, problem.Status);
        Assert.Equal(code, problem.Extensions["code"]);
    }

    [Fact]
    public async Task Answers_400_when_validation_fails()
    {
        _handler.HandleAsync(Arg.Any<Login.Command>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<Login.Response>(Error.Validation("Password", "'Password' must not be empty.")));

        var result = await _controller.Login(new LoginRequest { Email = "leo@example.com" }, _handler, Ct);

        Assert.Contains("Password", Assert.IsType<ValidationProblemDetails>(ControllerTestContext.Problem(result)).Errors.Keys);
    }
}
