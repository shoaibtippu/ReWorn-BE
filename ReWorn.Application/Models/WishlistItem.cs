using ReWorn.Common.Models;

namespace ReWorn.Application.Models;

public class WishlistItem : AuditedEntity<Guid>
{
    public Guid UserId { get; set; }
    public Guid ProductId { get; set; }

    public UserProfile User { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
