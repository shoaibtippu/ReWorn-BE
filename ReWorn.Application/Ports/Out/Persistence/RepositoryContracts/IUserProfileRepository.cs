using Microsoft.AspNetCore.Identity;
using ReWorn.Application.Models;

namespace ReWorn.Application.Ports.Out.Persistence.RepositoryContracts;

public interface IUserProfileRepository
{
    Task<(IdentityUser? identity, UserProfile? profile)> FindByEmailAsync(string email, CancellationToken ct = default);
    Task<(IdentityUser? identity, UserProfile? profile)> FindByIdentityIdAsync(string identityId, CancellationToken ct = default);
    Task<UserProfile?> FindByIdAsync(Guid id, CancellationToken ct = default);
    Task<UserProfile?> FindByUsernameAsync(string username, CancellationToken ct = default);
    Task CreateAsync(UserProfile profile, CancellationToken ct = default);
    Task UpdateAsync(UserProfile profile, CancellationToken ct = default);
}
