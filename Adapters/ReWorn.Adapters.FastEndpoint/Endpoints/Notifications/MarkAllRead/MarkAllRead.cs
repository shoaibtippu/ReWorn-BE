namespace ReWorn.Adapters.FastEndpoint.Endpoints.Notifications.MarkAllRead;

public class MarkAllRead(INotificationService notificationService) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Post("/api/v1/notifications/mark-all-read");
        Summary(s => { s.Summary = "Mark all notifications as read."; });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        await notificationService.MarkAllAsReadAsync(userId, ct);
        await Send.NoContentAsync(ct);
    }
}
