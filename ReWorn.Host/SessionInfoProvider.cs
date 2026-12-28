using System.Security.Claims;
using ReWorn.Common.Models;
using ReWorn.Common.Traits;

namespace ReWorn.Host;

public class SessionInfoProvider(IHttpContextAccessor httpContextAccessor) : ISessionInfoProvider
{
    public UserInfo? GetCurrentUser()
    {
        var user = httpContextAccessor.HttpContext?.User;

        if (user?.Identity?.IsAuthenticated != true) return null;

        var identityId = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var email = user.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
        var userIdStr = user.FindFirstValue("userId");
        var userId = userIdStr is not null ? Guid.Parse(userIdStr) : Guid.Empty;
        var roles = user.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

        return new UserInfo(userId, identityId, email, roles);
    }
}
