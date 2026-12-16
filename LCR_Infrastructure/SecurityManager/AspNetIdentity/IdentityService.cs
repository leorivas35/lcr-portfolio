using LCR_Application.Common.Results;
using LCR_Application.Common.Security;
using LCR_Domain.Entities;
using LCR_Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LCR_Infrastructure.SecurityManager.AspNetIdentity;

/// <summary>
/// <see cref="IIdentityService"/> over ASP.NET Core Identity. When the app moves to
/// Microsoft Entra ID, sign-in moves to Entra and this class keeps only what the app
/// itself stores (the profile).
/// </summary>
/// <param name="userManager">Identity's user API (password hashing, lockout, roles).</param>
/// <param name="context">The request's shared DbContext, also used by <paramref name="userManager"/>.</param>
internal sealed class IdentityService(UserManager<AppUser> userManager, ApplicationContext context) : IIdentityService
{
    /// <inheritdoc />
    public async Task<Result<RegisteredAccount>> RegisterAsync(
        string email,
        string password,
        string name,
        CancellationToken cancellationToken = default)
    {
        // EnableRetryOnFailure needs a user transaction to run inside the execution strategy,
        // so a retry repeats the whole unit (user + profile).
        var strategy = context.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async () =>
        {
            context.ChangeTracker.Clear();
            await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

            var user = new AppUser { UserName = email, Email = email };
            var created = await userManager.CreateAsync(user, password);
            if (!created.Succeeded)
            {
                return Result.Failure<RegisteredAccount>(ToError(created.Errors));
            }

            var profile = new Profile { OwnerId = user.Id, Name = name };
            context.Profiles.Add(profile);
            await context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return Result.Success(new RegisteredAccount(user.Id, profile.Id));
        });
    }

    /// <inheritdoc />
    public async Task<Result<AuthenticatedUser>> CheckCredentialsAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            // Same answer as a wrong password, so emails cannot be probed.
            return SecurityErrors.InvalidCredentials;
        }

        if (await userManager.IsLockedOutAsync(user))
        {
            return SecurityErrors.LockedOut;
        }

        if (!await userManager.CheckPasswordAsync(user, password))
        {
            // Counts toward lockout (IdentityOptions.Lockout).
            await userManager.AccessFailedAsync(user);
            return SecurityErrors.InvalidCredentials;
        }

        await userManager.ResetAccessFailedCountAsync(user);
        var roles = await userManager.GetRolesAsync(user);

        return new AuthenticatedUser(user.Id, user.Email ?? email, roles.ToList());
    }

    /// <summary>Turns Identity's errors into an Application error: duplicates are a Conflict, the rest a Validation error.</summary>
    private static Error ToError(IEnumerable<IdentityError> errors)
    {
        var list = errors.ToList();
        if (list.Any(e => e.Code is nameof(IdentityErrorDescriber.DuplicateEmail) or nameof(IdentityErrorDescriber.DuplicateUserName)))
        {
            return Error.Conflict("Account.EmailTaken", "An account with this email already exists.");
        }

        return Error.Validation(list
            .Select(e => new ValidationError(e.Code.StartsWith("Password", StringComparison.Ordinal) ? "Password" : "Account", e.Description))
            .ToList());
    }
}
