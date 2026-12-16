namespace HRHub.Infrastructure.Interceptors;

/// <summary>
/// Abstraction over "who is making this request", implemented in the Api project
/// using IHttpContextAccessor + the Entra ID (Azure AD) claims on the current
/// authenticated user. Kept as an interface here so Infrastructure does not need
/// to reference ASP.NET Core.
/// </summary>
public interface ICurrentUserService
{
    /// <summary>
    /// Stable identifier for the current user, preferring the Entra object id (oid claim),
    /// falling back to the user's UPN/email, then "system" when there is no authenticated user
    /// (e.g. design-time migrations, seeding, background jobs).
    /// </summary>
    string UserId { get; }
}
