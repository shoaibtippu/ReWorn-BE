using ReWorn.Common.Models;

namespace ReWorn.Application.Models;

public class Brand : AuditedEntity<Guid>
{
    public required string Name { get; set; }
    public string? Slug { get; set; }
    public string? LogoUrl { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Product> Products { get; set; } = [];
}
