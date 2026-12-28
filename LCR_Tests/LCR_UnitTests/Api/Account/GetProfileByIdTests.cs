using LCR_API.Features.Account;
using LCR_Application.Common.Results;
using LCR_Application.Common.Security;
using LCR_Application.Features.Profiles.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LCR_UnitTests.Api.Account;

/// <summary>AccountController.GetProfileById: GET api/account/profiles/{id}.</summary>
public sealed class GetProfileByIdTests
{
    private readonly ISender _sender = Substitute.For<ISender>();
    private readonly AccountController _controller;

    public GetProfileByIdTests()
    {
        _controller = ControllerTestContext.Prepare(new AccountController(_sender));
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Answers_200_with_the_profile()
    {
        var id = Guid.NewGuid();
        var profile = new GetProfileSingle.ProfileDto(id, "Leo", "Engineer", 2, 1, DateTime.UtcNow, null);
        _sender.Send(new GetProfileById.Query(id), Arg.Any<CancellationToken>()).Returns(Result.Success(profile));

        var result = await _controller.GetProfileById(id, Ct);

        Assert.Same(profile, Assert.IsType<OkObjectResult>(result.Result).Value);
    }

    [Fact]
    public async Task Answers_404_for_an_unknown_or_foreign_profile()
    {
        _sender.Send(Arg.Any<GetProfileById.Query>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<GetProfileSingle.ProfileDto>(Error.NotFound("Profile.NotFound", "Profile was not found.")));

        var result = await _controller.GetProfileById(Guid.NewGuid(), Ct);

        Assert.Equal(404, ControllerTestContext.Problem(result).Status);
    }

    [Fact]
    public async Task Answers_401_when_nobody_is_signed_in()
    {
        _sender.Send(Arg.Any<GetProfileById.Query>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<GetProfileSingle.ProfileDto>(SecurityErrors.NotSignedIn));

        var result = await _controller.GetProfileById(Guid.NewGuid(), Ct);

        Assert.Equal(401, ControllerTestContext.Problem(result).Status);
    }
}
