using LCR_API.Features.Account;
using LCR_Application.Common.Messaging;
using LCR_Application.Common.Results;
using LCR_Application.Features.Profiles.Queries;
using Microsoft.AspNetCore.Mvc;

namespace LCR_UnitTests.Api.Account;

/// <summary>AccountController.GetAddressByProfileId: GET api/account/profiles/{id}/address.</summary>
public sealed class GetAddressByProfileIdTests
{
    private readonly IQueryHandler<GetProfileAddress.Query, GetProfileAddress.AddressDto> _handler =
        Substitute.For<IQueryHandler<GetProfileAddress.Query, GetProfileAddress.AddressDto>>();

    private readonly AccountController _controller = ControllerTestContext.Create<AccountController>();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Answers_200_with_the_address()
    {
        var id = Guid.NewGuid();
        var address = new GetProfileAddress.AddressDto("1 Main St", "Miami", "FL", "33101", "USA");
        _handler.HandleAsync(new GetProfileAddress.Query(id), Arg.Any<CancellationToken>()).Returns(Result.Success(address));

        var result = await _controller.GetAddressByProfileId(id, _handler, Ct);

        Assert.Same(address, Assert.IsType<OkObjectResult>(result.Result).Value);
    }

    [Theory]
    [InlineData("Profile.NotFound")]
    [InlineData("Address.NotFound")]
    public async Task Answers_404_when_the_profile_or_its_address_is_missing(string code)
    {
        _handler.HandleAsync(Arg.Any<GetProfileAddress.Query>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<GetProfileAddress.AddressDto>(Error.NotFound(code, "Not found.")));

        var result = await _controller.GetAddressByProfileId(Guid.NewGuid(), _handler, Ct);

        var problem = ControllerTestContext.Problem(result);
        Assert.Equal(404, problem.Status);
        Assert.Equal(code, problem.Extensions["code"]);
    }
}
