namespace ReWorn.Application.Services;

public class WishlistService(
    IWishlistRepository wishlistRepository,
    IProductRepository productRepository) : IWishlistService
{
    public async Task<Result> AddToWishlistAsync(Guid userId, Guid productId, CancellationToken ct = default)
    {
        var product = await productRepository.GetByIdAsync(productId, ct);
        if (product is null)
            return Result.Failure(Error.NotFound("Product not found."));

        var existing = await wishlistRepository.GetAsync(userId, productId, ct);
        if (existing is not null)
            return Result.Failure(Error.Conflict("Product is already in your wishlist."));

        var item = new WishlistItem
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ProductId = productId
        };

        await wishlistRepository.CreateAsync(item, ct);

        await productRepository.IncrementWishlistCountAsync(productId, ct);

        return Result.Success();
    }

    public async Task<Result> RemoveFromWishlistAsync(Guid userId, Guid productId, CancellationToken ct = default)
    {
        var item = await wishlistRepository.GetAsync(userId, productId, ct);
        if (item is null)
            return Result.Failure(Error.NotFound("Product not found in wishlist."));

        await wishlistRepository.DeleteAsync(item, ct);

        await productRepository.DecrementWishlistCountAsync(productId, ct);

        return Result.Success();
    }

    public async Task<Result<IReadOnlyList<ProductSummaryResponse>>> GetWishlistAsync(Guid userId, CancellationToken ct = default)
    {
        var items = await wishlistRepository.GetByUserIdAsync(userId, ct);

        var responses = items
            .Where(w => w.Product is not null)
            .Select(w =>
            {
                var sorted = w.Product.Images.OrderBy(i => !i.IsCover).ThenBy(i => i.SortOrder).ToList();
                return new ProductSummaryResponse(
                    w.Product.Id, w.Product.Title, w.Product.Price, w.Product.IsNegotiable,
                    w.Product.Condition, w.Product.Status,
                    sorted.FirstOrDefault()?.Url,
                    sorted.Select(i => i.Url).ToList(),
                    w.Product.City, w.Product.Category?.Name, w.Product.Brand?.Name,
                    w.Product.Seller?.DisplayName ?? "Unknown", w.Product.SellerId,
                    w.Product.ViewCount, w.Product.WishlistCount, w.Product.CreatedAt);
            })
            .ToList();

        return Result.Success<IReadOnlyList<ProductSummaryResponse>>(responses);
    }

    public async Task<Result<bool>> IsInWishlistAsync(Guid userId, Guid productId, CancellationToken ct = default)
    {
        var item = await wishlistRepository.GetAsync(userId, productId, ct);
        return Result.Success(item is not null);
    }
}
