using ReWorn.Common.Models;

namespace ReWorn.Application.Models;

public class Review : FullyAuditedEntity<Guid>
{
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public Guid ReviewerId { get; set; }
    public Guid SellerId { get; set; }
    public Guid OrderId { get; set; }

    public UserProfile Reviewer { get; set; } = null!;
    public UserProfile Seller { get; set; } = null!;
}
