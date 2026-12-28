namespace ReWorn.Adapters.PostgreSql.Repositories;

public class ConversationRepository(ApplicationDbContext db) : IConversationRepository
{
    public async Task<Conversation?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await db.Conversations.AsNoTracking()
            .Include(c => c.Buyer)
            .Include(c => c.Seller)
            .Include(c => c.Product).ThenInclude(p => p.Images.Where(i => i.IsCover).Take(1))
            .FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<Conversation?> GetByParticipantsAndProductAsync(Guid buyerId, Guid sellerId, Guid productId, CancellationToken ct = default)
        => await db.Conversations.AsNoTracking()
            .FirstOrDefaultAsync(c => c.BuyerId == buyerId && c.SellerId == sellerId && c.ProductId == productId, ct);

    public async Task<IReadOnlyList<Conversation>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        => await db.Conversations.AsNoTracking()
            .Include(c => c.Buyer)
            .Include(c => c.Seller)
            .Include(c => c.Product).ThenInclude(p => p.Images.Where(i => i.IsCover).Take(1))
            .Where(c => c.BuyerId == userId || c.SellerId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(ct);

    public async Task<Guid> CreateAsync(Conversation conversation, CancellationToken ct = default)
    {
        await db.Conversations.AddAsync(conversation, ct);
        await db.SaveChangesAsync(ct);
        return conversation.Id;
    }

    public async Task UpdateAsync(Conversation conversation, CancellationToken ct = default)
    {
        db.Conversations.Update(conversation);
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<Message>> GetMessagesAsync(Guid conversationId, CancellationToken ct = default)
        => await db.Messages.AsNoTracking()
            .Include(m => m.Sender)
            .Where(m => m.ConversationId == conversationId)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync(ct);

    public async Task<Guid> AddMessageAsync(Message message, CancellationToken ct = default)
    {
        await db.Messages.AddAsync(message, ct);
        await db.SaveChangesAsync(ct);
        return message.Id;
    }
}
