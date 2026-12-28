using ReWorn.Application.Models;

namespace ReWorn.Application.Ports.Out.Persistence.RepositoryContracts;

public interface IWishlistRepository
{
    Task<WishlistItem?> GetAsync(Guid userId, Guid productId, CancellationToken ct = default);
    Task<IReadOnlyList<WishlistItem>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task CreateAsync(WishlistItem item, CancellationToken ct = default);
    Task DeleteAsync(WishlistItem item, CancellationToken ct = default);
}
