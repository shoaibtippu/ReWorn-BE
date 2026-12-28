namespace ReWorn.Application.Ports.Out.Messaging;

public interface INotificationPusher
{
    Task PushAsync(Guid userId, string title, string body, string? actionUrl = null, CancellationToken ct = default);
}
