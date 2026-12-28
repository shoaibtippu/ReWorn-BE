using Microsoft.AspNetCore.SignalR;
using ReWorn.Application.Ports.Out.Messaging;
using ReWorn.Host.Hubs;

namespace ReWorn.Host.Services;

public class SignalRChatNotifier(IHubContext<ChatHub> hubContext) : IChatNotifier
{
    public Task NotifyMessageAsync(string conversationId, string senderId, string content, CancellationToken ct = default)
        => hubContext.Clients.Group(conversationId)
            .SendAsync("ReceiveMessage", senderId, content, cancellationToken: ct);
}
