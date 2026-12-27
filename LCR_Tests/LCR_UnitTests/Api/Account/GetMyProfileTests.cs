using LCR_API.Features.Account;
using LCR_Application.Common.Results;
using LCR_Application.Common.Security;
using LCR_Application.Features.Profiles.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LCR_UnitTests.Api.Account;

/// <summary>AccountController.GetMyProfile: GET api/account/profiles/me.</summary>
public sealed class GetMyProfileTests
{
    private readonly ISender _sender = Substitute.For<ISender>();
    private readonly AccountController _controller;

    public GetMyProfileTests()
    {
        _controller = ControllerTestContext.Prepare(new AccountController(_sender));
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Answers_200_with_the_profile()
    {
        var profile = new GetProfileSingle.ProfileDto(Guid.NewGuid(), "Leo", "Engineer", 2, 1, DateTime.UtcNow, null);
        _sender.Send(Arg.Any<GetMyProfile.Query>(), Arg.Any<CancellationToken>()).Returns(Result.Success(profile));

        var result = await _controller.GetMyProfile(Ct);

        Assert.Same(profile, Assert.IsType<OkObjectResult>(result.Result).Value);
    }

    [Fact]
    public async Task Answers_404_when_the_user_has_no_profile()
    {
        _sender.Send(Arg.Any<GetMyProfile.Query>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<GetProfileSingle.ProfileDto>(Error.NotFound("Profile.NotFound", "You do not have a profile.")));

        var result = await _controller.GetMyProfile(Ct);

        Assert.Equal(404, ControllerTestContext.Problem(result).Status);
    }

    [Fact]
    public async Task Answers_401_when_nobody_is_signed_in()
    {
        _sender.Send(Arg.Any<GetMyProfile.Query>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<GetProfileSingle.ProfileDto>(SecurityErrors.NotSignedIn));

        var result = await _controller.GetMyProfile(Ct);

        Assert.Equal(401, ControllerTestContext.Problem(result).Status);
    }
}
