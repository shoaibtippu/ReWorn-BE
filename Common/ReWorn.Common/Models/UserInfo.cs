namespace ReWorn.Common.Models;

public record UserInfo(
    Guid UserId,
    string IdentityId,
    string Email,
    IReadOnlyList<string> Roles);
