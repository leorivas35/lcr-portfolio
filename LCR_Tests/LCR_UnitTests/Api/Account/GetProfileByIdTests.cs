using LCR_API.Features.Account;
using LCR_Application.Common.Messaging;
using LCR_Application.Common.Results;
using LCR_Application.Common.Security;
using LCR_Application.Features.Profiles.Queries;
using Microsoft.AspNetCore.Mvc;

namespace LCR_UnitTests.Api.Account;

/// <summary>AccountController.GetProfileById: GET api/account/profiles/{id}.</summary>
public sealed class GetProfileByIdTests
{
    private readonly IQueryHandler<GetProfileById.Query, GetProfileSingle.ProfileDto> _handler =
        Substitute.For<IQueryHandler<GetProfileById.Query, GetProfileSingle.ProfileDto>>();

    private readonly AccountController _controller = ControllerTestContext.Create<AccountController>();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Answers_200_with_the_profile()
    {
        var id = Guid.NewGuid();
        var profile = new GetProfileSingle.ProfileDto(id, "Leo", "Engineer", 2, 1, DateTime.UtcNow, null);
        _handler.HandleAsync(new GetProfileById.Query(id), Arg.Any<CancellationToken>()).Returns(Result.Success(profile));

        var result = await _controller.GetProfileById(id, _handler, Ct);

        Assert.Same(profile, Assert.IsType<OkObjectResult>(result.Result).Value);
    }

    [Fact]
    public async Task Answers_404_for_an_unknown_or_foreign_profile()
    {
        _handler.HandleAsync(Arg.Any<GetProfileById.Query>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<GetProfileSingle.ProfileDto>(Error.NotFound("Profile.NotFound", "Profile was not found.")));

        var result = await _controller.GetProfileById(Guid.NewGuid(), _handler, Ct);

        Assert.Equal(404, ControllerTestContext.Problem(result).Status);
    }

    [Fact]
    public async Task Answers_401_when_nobody_is_signed_in()
    {
        _handler.HandleAsync(Arg.Any<GetProfileById.Query>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<GetProfileSingle.ProfileDto>(SecurityErrors.NotSignedIn));

        var result = await _controller.GetProfileById(Guid.NewGuid(), _handler, Ct);

        Assert.Equal(401, ControllerTestContext.Problem(result).Status);
    }
}
