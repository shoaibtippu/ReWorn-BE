using Microsoft.AspNetCore.Identity;
using ReWorn.Common.Models;

namespace ReWorn.Application.Models;

public class UserProfile : FullyAuditedEntity<Guid>
{
    public required string UserIdentityId { get; set; }
    public string? DisplayName { get; set; }
    public string? Username { get; set; }
    public string? Bio { get; set; }
    public string? ImageUrl { get; set; }
    public string? PhoneNumber { get; set; }
    public string? City { get; set; }
    public bool IsVerifiedSeller { get; set; }
    public bool IsSuspended { get; set; }

    public IdentityUser UserIdentity { get; set; } = null!;

    public ICollection<Product> Products { get; set; } = [];
    public ICollection<WishlistItem> WishlistItems { get; set; } = [];
    public ICollection<Offer> SentOffers { get; set; } = [];
    public ICollection<Review> ReceivedReviews { get; set; } = [];
}
