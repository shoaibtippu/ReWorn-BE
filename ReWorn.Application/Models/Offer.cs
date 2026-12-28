using ReWorn.Application.Enum;
using ReWorn.Common.Models;

namespace ReWorn.Application.Models;

public class Offer : FullyAuditedEntity<Guid>
{
    public decimal Amount { get; set; }
    public OfferStatus Status { get; set; } = OfferStatus.Pending;
    public string? Message { get; set; }
    public DateTime? ExpiresAt { get; set; }

    public Guid BuyerId { get; set; }
    public Guid ProductId { get; set; }
    public Guid? ParentOfferId { get; set; }

    public UserProfile Buyer { get; set; } = null!;
    public Product Product { get; set; } = null!;
    public Offer? ParentOffer { get; set; }
    public ICollection<Offer> CounterOffers { get; set; } = [];
}
