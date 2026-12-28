namespace ReWorn.Adapters.FastEndpoint.Endpoints.Conversations.GetMessages;

public record GetMessagesEndpointRequest(Guid Id);

public class GetMessages(IConversationService conversationService) : Endpoint<GetMessagesEndpointRequest>
{
    public override void Configure()
    {
        Get("/api/v1/conversations/{Id}/messages");
        Summary(s => { s.Summary = "Get messages for a conversation."; });
    }

    public override async Task HandleAsync(GetMessagesEndpointRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var result = await conversationService.GetMessagesAsync(req.Id, userId, ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.OkAsync(result.Value!, ct);
    }
}
