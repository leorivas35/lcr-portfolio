using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace LCR_UnitTests.Api;

/// <summary>Creates a controller with just enough MVC plumbing to build ProblemDetails and touch the response.</summary>
internal static class ControllerTestContext
{
    private static readonly IServiceProvider s_services = BuildServices();

    public static TController Create<TController>()
        where TController : ControllerBase, new()
    {
        return new TController
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { RequestServices = s_services } },
            ProblemDetailsFactory = s_services.GetRequiredService<ProblemDetailsFactory>(),
        };
    }

    /// <summary>Reads the ProblemDetails out of an error result.</summary>
    public static ProblemDetails Problem(IActionResult result)
    {
        return Assert.IsAssignableFrom<ProblemDetails>(Assert.IsAssignableFrom<ObjectResult>(result).Value);
    }

    /// <summary>Same as <see cref="Problem(IActionResult)"/> for an <see cref="ActionResult{TValue}"/>.</summary>
    public static ProblemDetails Problem<T>(ActionResult<T> result)
    {
        return Problem(Assert.IsAssignableFrom<IActionResult>(result.Result));
    }

    private static IServiceProvider BuildServices()
    {
        var services = new ServiceCollection().AddLogging().AddProblemDetails();
        services.AddControllers();
        return services.BuildServiceProvider();
    }
}
