namespace ReWorn.Adapters.PostgreSql.Repositories;

public class ProductRepository(ApplicationDbContext db) : IProductRepository
{
    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await db.Products.AsNoTracking()
            .Include(p => p.Seller)
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<Product?> GetByIdWithImagesAsync(Guid id, CancellationToken ct = default)
        => await db.Products.AsNoTracking()
            .Include(p => p.Seller)
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images.OrderBy(i => i.SortOrder))
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(
        string? search, Guid? categoryId, List<Guid>? brandIds,
        ProductCondition? condition, decimal? minPrice, decimal? maxPrice,
        string? city, bool? isNegotiable, string? sortBy, bool sortAscending,
        int pageNumber, int pageSize, Guid? sellerId = null, CancellationToken ct = default)
    {
        var query = db.Products.AsNoTracking()
            .Include(p => p.Seller)
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images.Where(i => i.IsCover).Take(1))
            .Where(p => p.Status == ProductStatus.Active);

        if (sellerId.HasValue) query = query.Where(p => p.SellerId == sellerId.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Title.ToLower().Contains(search.ToLower()) ||
                                     (p.Description != null && p.Description.ToLower().Contains(search.ToLower())));

        if (categoryId.HasValue) query = query.Where(p => p.CategoryId == categoryId.Value);
        if (brandIds is { Count: > 0 }) query = query.Where(p => p.BrandId.HasValue && brandIds.Contains(p.BrandId.Value));
        if (condition.HasValue) query = query.Where(p => p.Condition == condition.Value);
        if (minPrice.HasValue) query = query.Where(p => p.Price >= minPrice.Value);
        if (maxPrice.HasValue) query = query.Where(p => p.Price <= maxPrice.Value);
        if (!string.IsNullOrWhiteSpace(city)) query = query.Where(p => p.City == city);
        if (isNegotiable.HasValue) query = query.Where(p => p.IsNegotiable == isNegotiable.Value);

        query = sortBy?.ToLower() switch
        {
            "price" => sortAscending ? query.OrderBy(p => p.Price) : query.OrderByDescending(p => p.Price),
            "views" => sortAscending ? query.OrderBy(p => p.ViewCount) : query.OrderByDescending(p => p.ViewCount),
            "wishlist" => sortAscending ? query.OrderBy(p => p.WishlistCount) : query.OrderByDescending(p => p.WishlistCount),
            _ => query.OrderByDescending(p => p.CreatedAt)
        };

        var totalCount = await query.CountAsync(ct);
        var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<Product>> GetBySellerIdAsync(Guid sellerId, CancellationToken ct = default)
        => await db.Products.AsNoTracking()
            .Include(p => p.Images.Where(i => i.IsCover).Take(1))
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Where(p => p.SellerId == sellerId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(ct);

    public async Task<Guid> CreateAsync(Product product, CancellationToken ct = default)
    {
        await db.Products.AddAsync(product, ct);
        await db.SaveChangesAsync(ct);
        return product.Id;
    }

    public async Task UpdateAsync(Product product, CancellationToken ct = default)
    {
        db.Products.Update(product);
        await db.SaveChangesAsync(ct);
    }

    public async Task IncrementViewCountAsync(Guid productId, CancellationToken ct = default)
    {
        await db.Products
            .Where(p => p.Id == productId)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.ViewCount, p => p.ViewCount + 1), ct);
    }

    public async Task IncrementWishlistCountAsync(Guid productId, CancellationToken ct = default)
    {
        await db.Products
            .Where(p => p.Id == productId)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.WishlistCount, p => p.WishlistCount + 1), ct);
    }

    public async Task DecrementWishlistCountAsync(Guid productId, CancellationToken ct = default)
    {
        await db.Products
            .Where(p => p.Id == productId && p.WishlistCount > 0)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.WishlistCount, p => p.WishlistCount - 1), ct);
    }

    public async Task DeleteAsync(Product product, CancellationToken ct = default)
    {
        db.Products.Remove(product);
        await db.SaveChangesAsync(ct);
    }
}
