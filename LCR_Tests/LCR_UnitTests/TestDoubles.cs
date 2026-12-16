using LCR_Application.Common.Security;

namespace LCR_UnitTests;

/// <summary>An <see cref="ICurrentUser"/> set up by each test.</summary>
internal sealed class FakeCurrentUser(string? userId, params string[] roles) : ICurrentUser
{
    public static FakeCurrentUser Anonymous => new(null);

    public string? UserId { get; } = userId;

    public bool IsAuthenticated => UserId is not null;

    public bool IsInRole(string role) => roles.Contains(role);
}
