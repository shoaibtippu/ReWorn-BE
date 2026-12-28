using ReWorn.Common.Models;

namespace ReWorn.Common.Traits;

public interface ISessionInfoProvider
{
    UserInfo? GetCurrentUser();
}
