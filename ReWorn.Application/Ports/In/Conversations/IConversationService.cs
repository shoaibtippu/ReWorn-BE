using ReWorn.Common.Models;
using ReWorn.Common.Results;

namespace ReWorn.Application.Ports.In.Conversations;

public record ConversationResponse(
    Guid Id,
    Guid BuyerId,
    string BuyerDisplayName,
    string? BuyerImageUrl,
    Guid SellerId,
    string SellerDisplayName,
    string? SellerImageUrl,
    Guid ProductId,
    string ProductTitle,
    string? ProductCoverImageUrl,
    int UnreadCount,
    DateTime CreatedAt);

public record MessageResponse(
    Guid Id,
    Guid SenderId,
    string SenderDisplayName,
    string Content,
    string? ImageUrl,
    bool IsRead,
    DateTime CreatedAt);

public record SendMessageRequest(string Content, string? ImageUrl);

public interface IConversationService
{
    Task<Result<Guid>> StartConversationAsync(Guid buyerId, Guid productId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ConversationResponse>>> GetConversationsAsync(Guid userId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<MessageResponse>>> GetMessagesAsync(Guid conversationId, Guid userId, CancellationToken ct = default);
    Task<Result<Guid>> SendMessageAsync(Guid conversationId, Guid senderId, SendMessageRequest request, CancellationToken ct = default);
}
