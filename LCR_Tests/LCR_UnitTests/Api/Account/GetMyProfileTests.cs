using LCR_API.Features.Account;
using LCR_Application.Common.Messaging;
using LCR_Application.Common.Results;
using LCR_Application.Common.Security;
using LCR_Application.Features.Profiles.Queries;
using Microsoft.AspNetCore.Mvc;

namespace LCR_UnitTests.Api.Account;

/// <summary>AccountController.GetMyProfile: GET api/account/profiles/me.</summary>
public sealed class GetMyProfileTests
{
    private readonly IQueryHandler<GetMyProfile.Query, GetProfileSingle.ProfileDto> _handler =
        Substitute.For<IQueryHandler<GetMyProfile.Query, GetProfileSingle.ProfileDto>>();

    private readonly AccountController _controller = ControllerTestContext.Create<AccountController>();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Answers_200_with_the_profile()
    {
        var profile = new GetProfileSingle.ProfileDto(Guid.NewGuid(), "Leo", "Engineer", 2, 1, DateTime.UtcNow, null);
        _handler.HandleAsync(Arg.Any<GetMyProfile.Query>(), Arg.Any<CancellationToken>()).Returns(Result.Success(profile));

        var result = await _controller.GetMyProfile(_handler, Ct);

        Assert.Same(profile, Assert.IsType<OkObjectResult>(result.Result).Value);
    }

    [Fact]
    public async Task Answers_404_when_the_user_has_no_profile()
    {
        _handler.HandleAsync(Arg.Any<GetMyProfile.Query>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<GetProfileSingle.ProfileDto>(Error.NotFound("Profile.NotFound", "You do not have a profile.")));

        var result = await _controller.GetMyProfile(_handler, Ct);

        Assert.Equal(404, ControllerTestContext.Problem(result).Status);
    }

    [Fact]
    public async Task Answers_401_when_nobody_is_signed_in()
    {
        _handler.HandleAsync(Arg.Any<GetMyProfile.Query>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<GetProfileSingle.ProfileDto>(SecurityErrors.NotSignedIn));

        var result = await _controller.GetMyProfile(_handler, Ct);

        Assert.Equal(401, ControllerTestContext.Problem(result).Status);
    }
}
