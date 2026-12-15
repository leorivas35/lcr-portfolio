using FluentValidation;
using LCR_Application.Common.Messaging;
using LCR_Application.Common.Results;
using LCR_Application.Common.Security;

namespace LCR_Application.Features.Profiles.Commands;

/// <summary>
/// Checks an email and password and issues a JWT access token. A command, not a query,
/// because a failed attempt counts toward the account lockout.
/// </summary>
public static class Login
{
    public sealed record Command(string Email, string Password) : ICommand<Response>;

    /// <summary>What the Angular client stores and sends back as "Authorization: Bearer {AccessToken}".</summary>
    public sealed record Response(
        string AccessToken,
        string TokenType,
        DateTime ExpiresAtUtc,
        string UserId,
        string Email,
        IReadOnlyList<string> Roles);

    internal sealed class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(c => c.Email).NotEmpty().MaximumLength(Register.EmailMaxLength);
            RuleFor(c => c.Password).NotEmpty().MaximumLength(Register.PasswordMaxLength);
        }
    }

    internal sealed class Handler(IIdentityService identity, ITokenService tokens) : ICommandHandler<Command, Response>
    {
        public async Task<Result<Response>> HandleAsync(Command command, CancellationToken cancellationToken = default)
        {
            var user = await identity.CheckCredentialsAsync(command.Email.Trim(), command.Password, cancellationToken);
            if (user.IsFailure)
            {
                return user.Error;
            }

            var token = tokens.CreateToken(user.Value);

            return new Response(token.Token, "Bearer", token.ExpiresAtUtc, user.Value.UserId, user.Value.Email, user.Value.Roles);
        }
    }
}
