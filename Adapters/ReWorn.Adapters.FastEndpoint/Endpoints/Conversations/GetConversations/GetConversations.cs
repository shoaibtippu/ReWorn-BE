namespace ReWorn.Adapters.FastEndpoint.Endpoints.Conversations.GetConversations;

public class GetConversations(IConversationService conversationService) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Get("/api/v1/conversations");
        Summary(s => { s.Summary = "Get all conversations for the current user."; });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var result = await conversationService.GetConversationsAsync(userId, ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.OkAsync(result.Value!, ct);
    }
}
