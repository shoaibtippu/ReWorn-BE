using ReWorn.Application.Models;

namespace ReWorn.Application.Ports.Out.Persistence.RepositoryContracts;

public interface IConversationRepository
{
    Task<Conversation?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Conversation?> GetByParticipantsAndProductAsync(Guid buyerId, Guid sellerId, Guid productId, CancellationToken ct = default);
    Task<IReadOnlyList<Conversation>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<Guid> CreateAsync(Conversation conversation, CancellationToken ct = default);
    Task UpdateAsync(Conversation conversation, CancellationToken ct = default);
    Task<IReadOnlyList<Message>> GetMessagesAsync(Guid conversationId, CancellationToken ct = default);
    Task<Guid> AddMessageAsync(Message message, CancellationToken ct = default);
}
