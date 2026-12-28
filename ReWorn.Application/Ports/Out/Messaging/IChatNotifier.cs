namespace ReWorn.Application.Ports.Out.Messaging;

public interface IChatNotifier
{
    Task NotifyMessageAsync(string conversationId, string senderId, string content, CancellationToken ct = default);
}
