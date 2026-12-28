namespace ReWorn.Adapters.PostgreSql.Repositories;

public class BrandRepository(ApplicationDbContext db) : IBrandRepository
{
    public async Task<IReadOnlyList<Brand>> GetAllActiveAsync(CancellationToken ct = default)
        => await db.Brands.AsNoTracking()
            .Where(b => b.IsActive)
            .OrderBy(b => b.Name)
            .ToListAsync(ct);

    public async Task<Brand?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await db.Brands.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id, ct);
}
