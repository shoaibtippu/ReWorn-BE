using Microsoft.AspNetCore.SignalR;
using ReWorn.Application.Ports.Out.Messaging;
using ReWorn.Host.Hubs;

namespace ReWorn.Host.Services;

public class SignalRNotificationPusher(IHubContext<ChatHub> hubContext) : INotificationPusher
{
    public Task PushAsync(Guid userId, string title, string body, string? actionUrl = null, CancellationToken ct = default)
        => hubContext.Clients.Group($"user_{userId}")
            .SendAsync("NewNotification", new { title, body, actionUrl }, cancellationToken: ct);
}
