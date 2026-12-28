namespace ReWorn.Adapters.PostgreSql.Repositories;

public class ProductImageRepository(ApplicationDbContext db) : IProductImageRepository
{
    public async Task<ProductImage?> GetByIdAsync(Guid imageId, CancellationToken ct = default)
        => await db.ProductImages.AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == imageId, ct);

    public async Task<IReadOnlyList<ProductImage>> GetByProductIdAsync(Guid productId, CancellationToken ct = default)
        => await db.ProductImages.AsNoTracking()
            .Where(i => i.ProductId == productId)
            .OrderBy(i => i.SortOrder)
            .ToListAsync(ct);

    public async Task<Guid> CreateAsync(ProductImage image, CancellationToken ct = default)
    {
        await db.ProductImages.AddAsync(image, ct);
        await db.SaveChangesAsync(ct);
        return image.Id;
    }

    public async Task DeleteAsync(ProductImage image, CancellationToken ct = default)
    {
        db.ProductImages.Remove(image);
        await db.SaveChangesAsync(ct);
    }

    public async Task SetCoverAsync(Guid productId, Guid imageId, CancellationToken ct = default)
    {
        await db.ProductImages
            .Where(i => i.ProductId == productId)
            .ExecuteUpdateAsync(s => s.SetProperty(i => i.IsCover, false), ct);

        await db.ProductImages
            .Where(i => i.Id == imageId)
            .ExecuteUpdateAsync(s => s.SetProperty(i => i.IsCover, true), ct);
    }
}
