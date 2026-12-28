using ReWorn.Common.Models;
using ReWorn.Common.Results;

namespace ReWorn.Application.Ports.In.Notifications;

public record NotificationResponse(Guid Id, string Title, string Body, string? ActionUrl, bool IsRead, DateTime CreatedAt);

public interface INotificationService
{
    Task<Result<IReadOnlyList<NotificationResponse>>> GetNotificationsAsync(Guid userId, CancellationToken ct = default);
    Task<Result> MarkAsReadAsync(Guid notificationId, Guid userId, CancellationToken ct = default);
    Task<Result> MarkAllAsReadAsync(Guid userId, CancellationToken ct = default);
    Task CreateNotificationAsync(Guid userId, string title, string body, string? actionUrl = null, CancellationToken ct = default);
}
