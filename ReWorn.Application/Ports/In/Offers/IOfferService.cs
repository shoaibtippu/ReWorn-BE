using ReWorn.Application.Enum;
using ReWorn.Common.Models;
using ReWorn.Common.Results;

namespace ReWorn.Application.Ports.In.Offers;

public record MakeOfferRequest(Guid ProductId, decimal Amount, string? Message);
public record CounterOfferRequest(decimal Amount, string? Message);

public record OfferResponse(
    Guid Id,
    Guid ProductId,
    string ProductTitle,
    Guid BuyerId,
    string BuyerDisplayName,
    decimal Amount,
    OfferStatus Status,
    string? Message,
    DateTime? ExpiresAt,
    Guid? ParentOfferId,
    DateTime CreatedAt);

public interface IOfferService
{
    Task<Result<Guid>> MakeOfferAsync(Guid buyerId, MakeOfferRequest request, CancellationToken ct = default);
    Task<Result> AcceptOfferAsync(Guid offerId, Guid sellerId, CancellationToken ct = default);
    Task<Result> RejectOfferAsync(Guid offerId, Guid sellerId, CancellationToken ct = default);
    Task<Result<Guid>> CounterOfferAsync(Guid offerId, Guid sellerId, CounterOfferRequest request, CancellationToken ct = default);
    Task<Result> UpdateOfferAsync(Guid offerId, Guid buyerId, decimal newAmount, string? newMessage, CancellationToken ct = default);
    Task<Result> WithdrawOfferAsync(Guid offerId, Guid buyerId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<OfferResponse>>> GetOffersForProductAsync(Guid productId, Guid sellerId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<OfferResponse>>> GetBuyerOffersAsync(Guid buyerId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<OfferResponse>>> GetSellerOffersAsync(Guid sellerId, CancellationToken ct = default);
}
