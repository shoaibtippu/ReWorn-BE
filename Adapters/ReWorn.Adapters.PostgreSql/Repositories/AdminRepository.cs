namespace ReWorn.Adapters.PostgreSql.Repositories;

public class AdminRepository(ApplicationDbContext db) : IAdminRepository
{
    public async Task<AdminStats> GetStatsAsync(CancellationToken ct = default)
    {
        var totalUsers = await db.Users.CountAsync(ct);
        var totalSellers = await db.Users.CountAsync(u => u.IsVerifiedSeller, ct);
        var totalListings = await db.Products.CountAsync(ct);
        var activeListings = await db.Products.CountAsync(p => p.Status == ProductStatus.Active, ct);
        var soldProducts = await db.Products.CountAsync(p => p.Status == ProductStatus.Sold, ct);
        var pendingReports = await db.Reports.CountAsync(r => !r.IsResolved, ct);

        return new AdminStats(totalUsers, totalSellers, totalListings, activeListings, soldProducts, pendingReports);
    }

    public async Task<IReadOnlyList<(Guid Id, string Email, string? DisplayName, bool IsVerifiedSeller, bool IsSuspended, DateTime CreatedAt)>> GetUsersAsync(string? search, CancellationToken ct = default)
    {
        var query = db.Users.AsNoTracking()
            .Include(u => u.UserIdentity)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(u =>
                (u.DisplayName != null && u.DisplayName.ToLower().Contains(search.ToLower())) ||
                (u.UserIdentity.Email != null && u.UserIdentity.Email.ToLower().Contains(search.ToLower())));

        var profiles = await query.OrderByDescending(u => u.CreatedAt).Take(100).ToListAsync(ct);

        return profiles.Select(p => (p.Id, p.UserIdentity.Email!, p.DisplayName, p.IsVerifiedSeller, p.IsSuspended, p.CreatedAt)).ToList();
    }

    public async Task<bool> ResolveReportAsync(Guid reportId, string adminNotes, CancellationToken ct = default)
    {
        var updated = await db.Reports
            .Where(r => r.Id == reportId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(r => r.IsResolved, true)
                .SetProperty(r => r.AdminNotes, adminNotes), ct);

        return updated > 0;
    }

    public async Task CreateReportAsync(Report report, CancellationToken ct = default)
    {
        await db.Reports.AddAsync(report, ct);
        await db.SaveChangesAsync(ct);
    }
}
