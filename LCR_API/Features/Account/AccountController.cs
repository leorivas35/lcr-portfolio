using LCR_API.Common;
using LCR_Application.Features.Profiles.Commands;
using LCR_Application.Features.Profiles.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace LCR_API.Features.Account;

/// <summary>Sign-up, sign-in (JWT), and the signed-in user's profile and address.</summary>
/// <param name="sender">MediatR: sends each command or query to its handler.</param>
[ApiController]
[Route("api/account")]
[Authorize]
[Produces("application/json")]
public sealed class AccountController(ISender sender) : ControllerBase
{
    /// <summary>Rate-limit policy for the anonymous endpoints (see Program.cs).</summary>
    public const string AuthRateLimitPolicy = "auth";

    /// <summary>Requests a client IP may make per window under <see cref="AuthRateLimitPolicy"/>.</summary>
    public const int AuthRateLimitPermits = 10;

    private const string GetProfileRouteName = "Account_GetProfileById";

    /// <summary>Signs in with email and password and returns a JWT access token.</summary>
    /// <param name="request">The credentials.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <response code="200">The token. Send it as "Authorization: Bearer {accessToken}".</response>
    /// <response code="401">Wrong email or password, or the account is locked.</response>
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(AuthRateLimitPolicy)]
    [ProducesResponseType(typeof(Login.Response), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<Login.Response>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new Login.Command(request.Email, request.Password), cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : this.ToActionResult(result.Error);
    }

    /// <summary>Creates a user account and its profile.</summary>
    /// <param name="request">Email, password and name.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <response code="201">The account was created. Location points to GetProfileById.</response>
    /// <response code="400">A field is missing or the password is too weak.</response>
    /// <response code="409">An account with this email already exists.</response>
    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting(AuthRateLimitPolicy)]
    [ProducesResponseType(typeof(Register.Response), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<Register.Response>> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new Register.Command(request.Email, request.Password, request.Name), cancellationToken);

        return result.IsSuccess
            ? CreatedAtRoute(GetProfileRouteName, new { id = result.Value.ProfileId }, result.Value)
            : this.ToActionResult(result.Error);
    }

    /// <summary>Reads the signed-in user's own profile.</summary>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <response code="200">The profile.</response>
    /// <response code="404">You do not have a profile.</response>
    [HttpGet("profiles/me")]
    [ProducesResponseType(typeof(GetProfileSingle.ProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetProfileSingle.ProfileDto>> GetMyProfile(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetMyProfile.Query(), cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : this.ToActionResult(result.Error);
    }

    /// <summary>Reads a profile. Only its owner and admins can read it.</summary>
    /// <param name="id">The profile's id.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <response code="200">The profile.</response>
    /// <response code="404">The profile does not exist or is not yours.</response>
    [HttpGet("profiles/{id:guid}", Name = GetProfileRouteName)]
    [ProducesResponseType(typeof(GetProfileSingle.ProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetProfileSingle.ProfileDto>> GetProfileById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetProfileById.Query(id), cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : this.ToActionResult(result.Error);
    }

    /// <summary>Reads the postal address of a profile's owner. Only the owner and admins can read it.</summary>
    /// <param name="id">The profile's id.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <response code="200">The address.</response>
    /// <response code="404">The profile does not exist, is not yours, or has no address.</response>
    [HttpGet("profiles/{id:guid}/address")]
    [ProducesResponseType(typeof(GetProfileAddress.AddressDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetProfileAddress.AddressDto>> GetAddressByProfileId(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetProfileAddress.Query(id), cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : this.ToActionResult(result.Error);
    }
}
