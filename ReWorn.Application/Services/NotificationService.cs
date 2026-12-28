using ReWorn.Application.Ports.Out.Messaging;

namespace ReWorn.Application.Services;

public class NotificationService(
    INotificationRepository notificationRepository,
    INotificationPusher notificationPusher) : INotificationService
{
    public async Task<Result<IReadOnlyList<NotificationResponse>>> GetNotificationsAsync(Guid userId, CancellationToken ct = default)
    {
        var notifications = await notificationRepository.GetByUserIdAsync(userId, ct);
        var responses = notifications.Select(n => new NotificationResponse(
            n.Id, n.Title, n.Body, n.ActionUrl, n.IsRead, n.CreatedAt)).ToList();

        return Result.Success<IReadOnlyList<NotificationResponse>>(responses);
    }

    public async Task<Result> MarkAsReadAsync(Guid notificationId, Guid userId, CancellationToken ct = default)
    {
        var notification = await notificationRepository.GetByIdAsync(notificationId, ct);
        if (notification is null)
            return Result.Failure(Error.NotFound("Notification not found."));

        if (notification.UserId != userId)
            return Result.Failure(Error.Forbidden("This notification does not belong to you."));

        notification.IsRead = true;
        await notificationRepository.UpdateAsync(notification, ct);
        return Result.Success();
    }

    public async Task<Result> MarkAllAsReadAsync(Guid userId, CancellationToken ct = default)
    {
        await notificationRepository.MarkAllAsReadAsync(userId, ct);
        return Result.Success();
    }

    public async Task CreateNotificationAsync(Guid userId, string title, string body, string? actionUrl = null, CancellationToken ct = default)
    {
        var notification = new Notification
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = title,
            Body = body,
            ActionUrl = actionUrl,
            IsRead = false
        };

        await notificationRepository.CreateAsync(notification, ct);

        // Fire and forget — don't let a SignalR failure break notification creation
        _ = notificationPusher.PushAsync(userId, title, body, actionUrl, ct);
    }
}
