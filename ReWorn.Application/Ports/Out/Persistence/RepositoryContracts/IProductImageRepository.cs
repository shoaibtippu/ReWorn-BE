using ReWorn.Application.Models;

namespace ReWorn.Application.Ports.Out.Persistence.RepositoryContracts;

public interface IProductImageRepository
{
    Task<ProductImage?> GetByIdAsync(Guid imageId, CancellationToken ct = default);
    Task<IReadOnlyList<ProductImage>> GetByProductIdAsync(Guid productId, CancellationToken ct = default);
    Task<Guid> CreateAsync(ProductImage image, CancellationToken ct = default);
    Task DeleteAsync(ProductImage image, CancellationToken ct = default);
    Task SetCoverAsync(Guid productId, Guid imageId, CancellationToken ct = default);
}
