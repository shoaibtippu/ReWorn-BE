namespace ReWorn.Adapters.PostgreSql.Repositories;

public class WishlistRepository(ApplicationDbContext db) : IWishlistRepository
{
    public async Task<WishlistItem?> GetAsync(Guid userId, Guid productId, CancellationToken ct = default)
        => await db.WishlistItems.AsNoTracking()
            .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId, ct);

    public async Task<IReadOnlyList<WishlistItem>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        => await db.WishlistItems.AsNoTracking()
            .Include(w => w.Product)
                .ThenInclude(p => p.Images.Where(i => i.IsCover).Take(1))
            .Include(w => w.Product.Category)
            .Include(w => w.Product.Brand)
            .Include(w => w.Product.Seller)
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync(ct);

    public async Task CreateAsync(WishlistItem item, CancellationToken ct = default)
    {
        await db.WishlistItems.AddAsync(item, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(WishlistItem item, CancellationToken ct = default)
    {
        db.WishlistItems.Remove(item);
        await db.SaveChangesAsync(ct);
    }
}
