using ReWorn.Common.Models;

namespace ReWorn.Application.Models;

public class Message : AuditedEntity<Guid>
{
    public required string Content { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsRead { get; set; }
    public Guid SenderId { get; set; }
    public Guid ConversationId { get; set; }

    public UserProfile Sender { get; set; } = null!;
    public Conversation Conversation { get; set; } = null!;
}
