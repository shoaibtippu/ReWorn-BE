using ReWorn.Application.Models;

namespace ReWorn.Application.Ports.Out.Persistence.RepositoryContracts;

public interface IOfferRepository
{
    Task<Offer?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Offer>> GetByProductIdAsync(Guid productId, CancellationToken ct = default);
    Task<IReadOnlyList<Offer>> GetByBuyerIdAsync(Guid buyerId, CancellationToken ct = default);
    Task<IReadOnlyList<Offer>> GetBySellerIdAsync(Guid sellerId, CancellationToken ct = default);
    Task<Guid> CreateAsync(Offer offer, CancellationToken ct = default);
    Task UpdateAsync(Offer offer, CancellationToken ct = default);
}
