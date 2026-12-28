using ReWorn.Common.Models;
using ReWorn.Common.Results;
using ReWorn.Application.Ports.In.Products;

namespace ReWorn.Application.Ports.In.Wishlist;

public interface IWishlistService
{
    Task<Result> AddToWishlistAsync(Guid userId, Guid productId, CancellationToken ct = default);
    Task<Result> RemoveFromWishlistAsync(Guid userId, Guid productId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ProductSummaryResponse>>> GetWishlistAsync(Guid userId, CancellationToken ct = default);
    Task<Result<bool>> IsInWishlistAsync(Guid userId, Guid productId, CancellationToken ct = default);
}
