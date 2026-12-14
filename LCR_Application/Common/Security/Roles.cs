namespace LCR_Application.Common.Security;

/// <summary>Role names used in authorization checks. Keep them in step with the AspNetRoles table (or Entra ID app roles later).</summary>
public static class Roles
{
    /// <summary>Can read every profile and address.</summary>
    public const string Admin = "Admin";
}
