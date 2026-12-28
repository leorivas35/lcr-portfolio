using LCR_API.Features.Account;
using LCR_Application.Common.Results;
using LCR_Application.Features.Profiles.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LCR_UnitTests.Api.Account;

/// <summary>AccountController.Register: POST api/account/register.</summary>
public sealed class RegisterTests
{
    private readonly ISender _sender = Substitute.For<ISender>();
    private readonly AccountController _controller;

    public RegisterTests()
    {
        _controller = ControllerTestContext.Prepare(new AccountController(_sender));
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static RegisterRequest Request() => new() { Email = "leo@example.com", Password = "Passw0rd!", Name = "Leo" };

    [Fact]
    public async Task Answers_201_pointing_at_the_new_profile()
    {
        var response = new Register.Response("user-1", Guid.NewGuid(), "leo@example.com");
        _sender.Send(new Register.Command("leo@example.com", "Passw0rd!", "Leo"), Arg.Any<CancellationToken>())
            .Returns(Result.Success(response));

        var result = await _controller.Register(Request(), Ct);

        var created = Assert.IsType<CreatedAtRouteResult>(result.Result);
        Assert.Equal("Account_GetProfileById", created.RouteName);
        Assert.Equal(response.ProfileId, created.RouteValues!["id"]);
        Assert.Same(response, created.Value);
    }

    [Fact]
    public async Task Answers_409_when_the_email_is_taken()
    {
        _sender.Send(Arg.Any<Register.Command>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<Register.Response>(Error.Conflict("Account.EmailTaken", "An account with this email already exists.")));

        var result = await _controller.Register(Request(), Ct);

        var problem = ControllerTestContext.Problem(result);
        Assert.Equal(409, problem.Status);
        Assert.Equal("Account.EmailTaken", problem.Extensions["code"]);
    }

    [Fact]
    public async Task Answers_400_for_a_weak_password()
    {
        _sender.Send(Arg.Any<Register.Command>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<Register.Response>(Error.Validation("Password", "Passwords must have at least one digit ('0'-'9').")));

        var result = await _controller.Register(Request(), Ct);

        var problem = Assert.IsType<ValidationProblemDetails>(ControllerTestContext.Problem(result));
        Assert.Equal(["Passwords must have at least one digit ('0'-'9')."], problem.Errors["Password"]);
    }
}
