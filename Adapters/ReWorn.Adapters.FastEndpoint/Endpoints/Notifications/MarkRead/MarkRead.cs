namespace ReWorn.Adapters.FastEndpoint.Endpoints.Notifications.MarkRead;

public record MarkReadEndpointRequest(Guid Id);

public class MarkRead(INotificationService notificationService) : Endpoint<MarkReadEndpointRequest>
{
    public override void Configure()
    {
        Post("/api/v1/notifications/{Id}/read");
        Summary(s => { s.Summary = "Mark a single notification as read."; });
    }

    public override async Task HandleAsync(MarkReadEndpointRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var result = await notificationService.MarkAsReadAsync(req.Id, userId, ct);
        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
