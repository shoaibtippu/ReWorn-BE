namespace ReWorn.Adapters.PostgreSql.Repositories;

public class UserProfileRepository(ApplicationDbContext db, UserManager<IdentityUser> userManager) : IUserProfileRepository
{
    public async Task<(IdentityUser? identity, UserProfile? profile)> FindByEmailAsync(string email, CancellationToken ct = default)
    {
        var identity = await userManager.FindByEmailAsync(email);
        if (identity is null) return (null, null);

        var profile = await db.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.UserIdentityId == identity.Id, ct);

        return (identity, profile);
    }

    public async Task<(IdentityUser? identity, UserProfile? profile)> FindByIdentityIdAsync(string identityId, CancellationToken ct = default)
    {
        var identity = await userManager.FindByIdAsync(identityId);
        if (identity is null) return (null, null);

        var profile = await db.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.UserIdentityId == identityId, ct);

        return (identity, profile);
    }

    public async Task<UserProfile?> FindByIdAsync(Guid id, CancellationToken ct = default)
        => await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<UserProfile?> FindByUsernameAsync(string username, CancellationToken ct = default)
        => await db.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username != null && u.Username.ToLower() == username.ToLower(), ct);

    public async Task CreateAsync(UserProfile profile, CancellationToken ct = default)
    {
        await db.Users.AddAsync(profile, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(UserProfile profile, CancellationToken ct = default)
    {
        db.Users.Update(profile);
        await db.SaveChangesAsync(ct);
    }
}
