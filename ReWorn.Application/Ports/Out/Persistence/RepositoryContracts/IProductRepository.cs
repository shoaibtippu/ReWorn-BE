using ReWorn.Application.Enum;
using ReWorn.Application.Models;

namespace ReWorn.Application.Ports.Out.Persistence.RepositoryContracts;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Product?> GetByIdWithImagesAsync(Guid id, CancellationToken ct = default);
    Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(
        string? search, Guid? categoryId, List<Guid>? brandIds,
        ProductCondition? condition, decimal? minPrice, decimal? maxPrice,
        string? city, bool? isNegotiable, string? sortBy, bool sortAscending,
        int pageNumber, int pageSize, Guid? sellerId = null, CancellationToken ct = default);
    Task<IReadOnlyList<Product>> GetBySellerIdAsync(Guid sellerId, CancellationToken ct = default);
    Task IncrementViewCountAsync(Guid productId, CancellationToken ct = default);
    Task IncrementWishlistCountAsync(Guid productId, CancellationToken ct = default);
    Task DecrementWishlistCountAsync(Guid productId, CancellationToken ct = default);
    Task<Guid> CreateAsync(Product product, CancellationToken ct = default);
    Task UpdateAsync(Product product, CancellationToken ct = default);
    Task DeleteAsync(Product product, CancellationToken ct = default);
}
