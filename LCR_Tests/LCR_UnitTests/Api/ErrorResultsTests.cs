using LCR_API.Common;
using LCR_Application.Common.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace LCR_UnitTests.Api;

public sealed class ErrorResultsTests
{
    private sealed class TestController : ControllerBase;

    private static TestController NewController()
    {
        var services = new ServiceCollection().AddLogging().AddProblemDetails();
        services.AddControllers();
        var provider = services.BuildServiceProvider();

        return new TestController
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { RequestServices = provider } },
            ProblemDetailsFactory = provider.GetRequiredService<ProblemDetailsFactory>(),
        };
    }

    [Theory]
    [InlineData(ErrorType.NotFound, 404)]
    [InlineData(ErrorType.Conflict, 409)]
    [InlineData(ErrorType.Unauthorized, 401)]
    [InlineData(ErrorType.Forbidden, 403)]
    [InlineData(ErrorType.Failure, 400)]
    public void Errors_map_to_problem_details_with_the_right_status(ErrorType type, int status)
    {
        var result = NewController().ToActionResult(new Error("Some.Code", "Message", type));

        var problem = Assert.IsType<ProblemDetails>(Assert.IsType<ObjectResult>(result).Value);
        Assert.Equal(status, problem.Status);
        Assert.Equal("Some.Code", problem.Extensions["code"]);
    }

    [Fact]
    public void Validation_errors_list_each_field()
    {
        var error = Error.Validation([new ValidationError("Name", "Required."), new ValidationError("File.Length", "Too big.")]);

        var result = NewController().ToActionResult(error);

        var problem = Assert.IsType<ValidationProblemDetails>(Assert.IsAssignableFrom<ObjectResult>(result).Value);
        Assert.Equal(400, problem.Status);
        Assert.Equal(["Required."], problem.Errors["Name"]);
        Assert.Equal(["Too big."], problem.Errors["File.Length"]);
    }
}
