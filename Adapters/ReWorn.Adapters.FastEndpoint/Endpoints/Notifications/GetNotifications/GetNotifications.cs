namespace ReWorn.Adapters.FastEndpoint.Endpoints.Notifications.GetNotifications;

public class GetNotifications(INotificationService notificationService) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Get("/api/v1/notifications");
        Summary(s => { s.Summary = "Get notifications for the current user."; });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var result = await notificationService.GetNotificationsAsync(userId, ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.OkAsync(result.Value!, ct);
    }
}
