using ReWorn.Application.Enum;
using ReWorn.Common.Models;

namespace ReWorn.Application.Models;

public class Product : FullyAuditedEntity<Guid>
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? OriginalPrice { get; set; }
    public bool IsNegotiable { get; set; }
    public decimal? MinAcceptablePrice { get; set; }

    public ProductCondition Condition { get; set; }
    public ProductStatus Status { get; set; } = ProductStatus.Draft;

    public string? Size { get; set; }
    public string? Color { get; set; }
    public string? Measurements { get; set; }
    public string? Defects { get; set; }
    public string? City { get; set; }

    public int ViewCount { get; set; }
    public int WishlistCount { get; set; }

    public Guid SellerId { get; set; }
    public Guid CategoryId { get; set; }
    public Guid? BrandId { get; set; }

    public UserProfile Seller { get; set; } = null!;
    public Category Category { get; set; } = null!;
    public Brand? Brand { get; set; }

    public ICollection<ProductImage> Images { get; set; } = [];
    public ICollection<WishlistItem> WishlistItems { get; set; } = [];
    public ICollection<Offer> Offers { get; set; } = [];
    public ICollection<Conversation> Conversations { get; set; } = [];
}
