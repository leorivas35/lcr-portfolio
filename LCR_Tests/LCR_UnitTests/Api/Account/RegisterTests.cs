using LCR_API.Features.Account;
using LCR_Application.Common.Messaging;
using LCR_Application.Common.Results;
using LCR_Application.Features.Profiles.Commands;
using Microsoft.AspNetCore.Mvc;

namespace LCR_UnitTests.Api.Account;

/// <summary>AccountController.Register: POST api/account/register.</summary>
public sealed class RegisterTests
{
    private readonly ICommandHandler<Register.Command, Register.Response> _handler =
        Substitute.For<ICommandHandler<Register.Command, Register.Response>>();

    private readonly AccountController _controller = ControllerTestContext.Create<AccountController>();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static RegisterRequest Request() => new() { Email = "leo@example.com", Password = "Passw0rd!", Name = "Leo" };

    [Fact]
    public async Task Answers_201_pointing_at_the_new_profile()
    {
        var response = new Register.Response("user-1", Guid.NewGuid(), "leo@example.com");
        _handler.HandleAsync(new Register.Command("leo@example.com", "Passw0rd!", "Leo"), Arg.Any<CancellationToken>())
            .Returns(Result.Success(response));

        var result = await _controller.Register(Request(), _handler, Ct);

        var created = Assert.IsType<CreatedAtRouteResult>(result.Result);
        Assert.Equal("Account_GetProfileById", created.RouteName);
        Assert.Equal(response.ProfileId, created.RouteValues!["id"]);
        Assert.Same(response, created.Value);
    }

    [Fact]
    public async Task Answers_409_when_the_email_is_taken()
    {
        _handler.HandleAsync(Arg.Any<Register.Command>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<Register.Response>(Error.Conflict("Account.EmailTaken", "An account with this email already exists.")));

        var result = await _controller.Register(Request(), _handler, Ct);

        var problem = ControllerTestContext.Problem(result);
        Assert.Equal(409, problem.Status);
        Assert.Equal("Account.EmailTaken", problem.Extensions["code"]);
    }

    [Fact]
    public async Task Answers_400_for_a_weak_password()
    {
        _handler.HandleAsync(Arg.Any<Register.Command>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<Register.Response>(Error.Validation("Password", "Passwords must have at least one digit ('0'-'9').")));

        var result = await _controller.Register(Request(), _handler, Ct);

        var problem = Assert.IsType<ValidationProblemDetails>(ControllerTestContext.Problem(result));
        Assert.Equal(["Passwords must have at least one digit ('0'-'9')."], problem.Errors["Password"]);
    }
}
