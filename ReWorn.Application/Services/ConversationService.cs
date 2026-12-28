namespace ReWorn.Application.Services;

public class ConversationService(
    IConversationRepository conversationRepository,
    IProductRepository productRepository) : IConversationService
{
    public async Task<Result<Guid>> StartConversationAsync(Guid buyerId, Guid productId, CancellationToken ct = default)
    {
        var product = await productRepository.GetByIdAsync(productId, ct);
        if (product is null)
            return Result.Failure<Guid>(Error.NotFound("Product not found."));

        if (product.SellerId == buyerId)
            return Result.Failure<Guid>(Error.Validation("You cannot start a conversation about your own listing."));

        var existing = await conversationRepository.GetByParticipantsAndProductAsync(buyerId, product.SellerId, productId, ct);
        if (existing is not null)
            return Result.Success(existing.Id);

        var conversation = new Conversation
        {
            Id = Guid.NewGuid(),
            BuyerId = buyerId,
            SellerId = product.SellerId,
            ProductId = productId
        };

        var id = await conversationRepository.CreateAsync(conversation, ct);
        return Result.Success(id);
    }

    public async Task<Result<IReadOnlyList<ConversationResponse>>> GetConversationsAsync(Guid userId, CancellationToken ct = default)
    {
        var conversations = await conversationRepository.GetByUserIdAsync(userId, ct);

        var responses = conversations.Select(c =>
        {
            var unread = c.Messages.Count(m => !m.IsRead && m.SenderId != userId);
            return new ConversationResponse(
                c.Id, c.BuyerId, c.Buyer?.DisplayName ?? "", c.Buyer?.ImageUrl,
                c.SellerId, c.Seller?.DisplayName ?? "", c.Seller?.ImageUrl,
                c.ProductId, c.Product?.Title ?? "",
                c.Product?.Images.FirstOrDefault(i => i.IsCover)?.Url,
                unread, c.CreatedAt);
        }).ToList();

        return Result.Success<IReadOnlyList<ConversationResponse>>(responses);
    }

    public async Task<Result<IReadOnlyList<MessageResponse>>> GetMessagesAsync(Guid conversationId, Guid userId, CancellationToken ct = default)
    {
        var conversation = await conversationRepository.GetByIdAsync(conversationId, ct);
        if (conversation is null)
            return Result.Failure<IReadOnlyList<MessageResponse>>(Error.NotFound("Conversation not found."));

        if (conversation.BuyerId != userId && conversation.SellerId != userId)
            return Result.Failure<IReadOnlyList<MessageResponse>>(Error.Forbidden("You are not part of this conversation."));

        var messages = await conversationRepository.GetMessagesAsync(conversationId, ct);

        var responses = messages.Select(m => new MessageResponse(
            m.Id, m.SenderId, m.Sender?.DisplayName ?? "", m.Content, m.ImageUrl, m.IsRead, m.CreatedAt)).ToList();

        return Result.Success<IReadOnlyList<MessageResponse>>(responses);
    }

    public async Task<Result<Guid>> SendMessageAsync(Guid conversationId, Guid senderId, SendMessageRequest request, CancellationToken ct = default)
    {
        var conversation = await conversationRepository.GetByIdAsync(conversationId, ct);
        if (conversation is null)
            return Result.Failure<Guid>(Error.NotFound("Conversation not found."));

        if (conversation.BuyerId != senderId && conversation.SellerId != senderId)
            return Result.Failure<Guid>(Error.Forbidden("You are not part of this conversation."));

        if (conversation.IsBlockedByBuyer || conversation.IsBlockedBySeller)
            return Result.Failure<Guid>(Error.Validation("This conversation is blocked."));

        var message = new Message
        {
            Id = Guid.NewGuid(),
            ConversationId = conversationId,
            SenderId = senderId,
            Content = request.Content,
            ImageUrl = request.ImageUrl,
            IsRead = false
        };

        var id = await conversationRepository.AddMessageAsync(message, ct);
        return Result.Success(id);
    }
}
