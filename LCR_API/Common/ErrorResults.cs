using LCR_Application.Common.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace LCR_API.Common;

/// <summary>Turns an Application <see cref="Error"/> into an RFC 9457 problem response.</summary>
public static class ErrorResults
{
    /// <summary>The HTTP status for each kind of error.</summary>
    public static int StatusCodeFor(ErrorType type) => type switch
    {
        ErrorType.Validation => StatusCodes.Status400BadRequest,
        ErrorType.NotFound => StatusCodes.Status404NotFound,
        ErrorType.Conflict => StatusCodes.Status409Conflict,
        ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
        ErrorType.Forbidden => StatusCodes.Status403Forbidden,
        _ => StatusCodes.Status400BadRequest,
    };

    /// <summary>
    /// A ValidationProblemDetails (field name to messages) for validation errors, which
    /// Angular forms can map onto their controls; a ProblemDetails with a "code" otherwise.
    /// </summary>
    public static ActionResult ToActionResult(this ControllerBase controller, Error error)
    {
        if (error.Type == ErrorType.Validation)
        {
            var modelState = new ModelStateDictionary();
            foreach (var failure in error.ValidationErrors ?? [])
            {
                modelState.AddModelError(failure.PropertyName, failure.Message);
            }

            var validation = controller.ValidationProblem(modelStateDictionary: modelState);
            if (validation is ObjectResult { Value: ProblemDetails details })
            {
                details.Extensions["code"] = error.Code;
            }

            return validation;
        }

        var problem = controller.Problem(detail: error.Message, statusCode: StatusCodeFor(error.Type));
        if (problem is ObjectResult { Value: ProblemDetails problemDetails })
        {
            problemDetails.Extensions["code"] = error.Code;
        }

        return problem;
    }
}
