using System.Security.Claims;
using LCR_Application.Common.Security;
using LCR_Infrastructure.SecurityManager.Jwt;

namespace LCR_API.Security;

/// <summary><see cref="ICurrentUser"/> read from the validated access token of the current request.</summary>
/// <param name="accessor">Gives access to the current HttpContext.</param>
internal sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    /// <inheritdoc />
    /// <remarks>"oid" first, so Microsoft Entra ID tokens work later; then "sub" from this API's own tokens.</remarks>
    public string? UserId =>
        Principal?.FindFirstValue(TokenClaims.EntraObjectId)
        ?? Principal?.FindFirstValue(TokenClaims.Subject)
        ?? Principal?.FindFirstValue(ClaimTypes.NameIdentifier);

    /// <inheritdoc />
    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true && UserId is not null;

    /// <inheritdoc />
    public bool IsInRole(string role) => Principal?.IsInRole(role) == true;
}
