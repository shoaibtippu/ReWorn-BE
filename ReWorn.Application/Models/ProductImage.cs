using ReWorn.Common.Models;

namespace ReWorn.Application.Models;

public class ProductImage : AuditedEntity<Guid>
{
    public required string Url { get; set; }
    public bool IsCover { get; set; }
    public int SortOrder { get; set; }
    public Guid ProductId { get; set; }

    public Product Product { get; set; } = null!;
}
