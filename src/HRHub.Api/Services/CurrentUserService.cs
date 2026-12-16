using System.Security.Claims;
using HRHub.Infrastructure.Interceptors;

namespace HRHub.Api.Services;

/// <summary>
/// Resolves the authenticated Entra ID (Azure AD) user for the current HTTP request.
/// Prefers the Entra object id (oid claim) as the stable identifier, falling back to
/// UPN/email, then "system" for requests with no authenticated user (e.g. none, since
/// every endpoint requires [Authorize], but this also covers background/design-time use).
/// </summary>
public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string UserId
    {
        get
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user?.Identity?.IsAuthenticated != true)
            {
                return "system";
            }

            // "oid" (object id) is the stable, non-reassignable identifier Entra ID issues per user.
            var objectId = user.FindFirstValue("oid") ?? user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrWhiteSpace(objectId))
            {
                return objectId;
            }

            var upn = user.FindFirstValue("preferred_username")
                ?? user.FindFirstValue(ClaimTypes.Upn)
                ?? user.FindFirstValue(ClaimTypes.Email);

            return !string.IsNullOrWhiteSpace(upn) ? upn : "system";
        }
    }
}
