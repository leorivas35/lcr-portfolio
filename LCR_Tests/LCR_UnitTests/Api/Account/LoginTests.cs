using LCR_API.Features.Account;
using LCR_Application.Common.Results;
using LCR_Application.Common.Security;
using LCR_Application.Features.Profiles.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LCR_UnitTests.Api.Account;

/// <summary>AccountController.Login: POST api/account/login.</summary>
public sealed class LoginTests
{
    private readonly ISender _sender = Substitute.For<ISender>();
    private readonly AccountController _controller;

    public LoginTests()
    {
        _controller = ControllerTestContext.Prepare(new AccountController(_sender));
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Answers_200_with_the_token()
    {
        var response = new Login.Response("jwt", "Bearer", DateTime.UtcNow.AddHours(1), "user-1", "leo@example.com", []);
        _sender.Send(new Login.Command("leo@example.com", "Passw0rd!"), Arg.Any<CancellationToken>()).Returns(Result.Success(response));

        var result = await _controller.Login(new LoginRequest { Email = "leo@example.com", Password = "Passw0rd!" }, Ct);

        Assert.Same(response, Assert.IsType<OkObjectResult>(result.Result).Value);
    }

    [Theory]
    [InlineData("Auth.InvalidCredentials")]
    [InlineData("Auth.LockedOut")]
    public async Task Answers_401_for_wrong_credentials_or_a_locked_account(string code)
    {
        var error = code == "Auth.LockedOut" ? SecurityErrors.LockedOut : SecurityErrors.InvalidCredentials;
        _sender.Send(Arg.Any<Login.Command>(), Arg.Any<CancellationToken>()).Returns(Result.Failure<Login.Response>(error));

        var result = await _controller.Login(new LoginRequest { Email = "leo@example.com", Password = "wrong" }, Ct);

        var problem = ControllerTestContext.Problem(result);
        Assert.Equal(401, problem.Status);
        Assert.Equal(code, problem.Extensions["code"]);
    }

    [Fact]
    public async Task Answers_400_when_validation_fails()
    {
        _sender.Send(Arg.Any<Login.Command>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<Login.Response>(Error.Validation("Password", "'Password' must not be empty.")));

        var result = await _controller.Login(new LoginRequest { Email = "leo@example.com" }, Ct);

        Assert.Contains("Password", Assert.IsType<ValidationProblemDetails>(ControllerTestContext.Problem(result)).Errors.Keys);
    }
}
