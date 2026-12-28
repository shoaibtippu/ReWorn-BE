using ReWorn.Application.Ports.Out.Messaging;

namespace ReWorn.Adapters.FastEndpoint.Endpoints.Conversations.SendMessage;

public record SendMessageEndpointRequest(Guid Id, string Content, string? ImageUrl);

public class SendMessage(
    IConversationService conversationService,
    IChatNotifier chatNotifier) : Endpoint<SendMessageEndpointRequest>
{
    public override void Configure()
    {
        Post("/api/v1/conversations/{Id}/messages");
        Summary(s => { s.Summary = "Send a message in a conversation."; });
    }

    public override async Task HandleAsync(SendMessageEndpointRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var senderId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var result = await conversationService.SendMessageAsync(req.Id, senderId,
            new SendMessageRequest(req.Content, req.ImageUrl), ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        // Broadcast to all conversation participants via SignalR
        await chatNotifier.NotifyMessageAsync(req.Id.ToString(), senderId.ToString(), req.Content, ct);

        await Send.OkAsync(new { messageId = result.Value }, ct);
    }
}
