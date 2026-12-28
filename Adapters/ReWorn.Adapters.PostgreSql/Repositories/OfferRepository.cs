namespace ReWorn.Adapters.PostgreSql.Repositories;

public class OfferRepository(ApplicationDbContext db) : IOfferRepository
{
    public async Task<Offer?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await db.Offers.AsNoTracking()
            .Include(o => o.Buyer)
            .Include(o => o.Product)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task<IReadOnlyList<Offer>> GetByProductIdAsync(Guid productId, CancellationToken ct = default)
        => await db.Offers.AsNoTracking()
            .Include(o => o.Buyer)
            .Include(o => o.Product)
            .Where(o => o.ProductId == productId && o.ParentOfferId == null)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Offer>> GetByBuyerIdAsync(Guid buyerId, CancellationToken ct = default)
        => await db.Offers.AsNoTracking()
            .Include(o => o.Product)
            .Where(o => o.BuyerId == buyerId && o.ParentOfferId == null)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Offer>> GetBySellerIdAsync(Guid sellerId, CancellationToken ct = default)
        => await db.Offers.AsNoTracking()
            .Include(o => o.Buyer)
            .Include(o => o.Product)
            .Where(o => o.Product.SellerId == sellerId && o.ParentOfferId == null)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(ct);

    public async Task<Guid> CreateAsync(Offer offer, CancellationToken ct = default)
    {
        await db.Offers.AddAsync(offer, ct);
        await db.SaveChangesAsync(ct);
        return offer.Id;
    }

    public async Task UpdateAsync(Offer offer, CancellationToken ct = default)
    {
        db.Offers.Update(offer);
        await db.SaveChangesAsync(ct);
    }
}
