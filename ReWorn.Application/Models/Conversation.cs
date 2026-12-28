using ReWorn.Common.Models;

namespace ReWorn.Application.Models;

public class Conversation : AuditedEntity<Guid>
{
    public Guid BuyerId { get; set; }
    public Guid SellerId { get; set; }
    public Guid ProductId { get; set; }
    public bool IsBlockedByBuyer { get; set; }
    public bool IsBlockedBySeller { get; set; }

    public UserProfile Buyer { get; set; } = null!;
    public UserProfile Seller { get; set; } = null!;
    public Product Product { get; set; } = null!;
    public ICollection<Message> Messages { get; set; } = [];
}
