using ReWorn.Common.Models;

namespace ReWorn.Application.Models;

public class Notification : AuditedEntity<Guid>
{
    public required string Title { get; set; }
    public required string Body { get; set; }
    public string? ActionUrl { get; set; }
    public bool IsRead { get; set; }
    public Guid UserId { get; set; }

    public UserProfile User { get; set; } = null!;
}
