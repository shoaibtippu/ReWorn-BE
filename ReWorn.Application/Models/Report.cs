using ReWorn.Common.Models;

namespace ReWorn.Application.Models;

public class Report : AuditedEntity<Guid>
{
    public required string Reason { get; set; }
    public string? Details { get; set; }
    public string? AdminNotes { get; set; }
    public bool IsResolved { get; set; }

    public Guid ReportedByUserId { get; set; }
    public Guid? ReportedProductId { get; set; }
    public Guid? ReportedUserId { get; set; }
    public Guid? ReportedConversationId { get; set; }

    public UserProfile ReportedBy { get; set; } = null!;
}
