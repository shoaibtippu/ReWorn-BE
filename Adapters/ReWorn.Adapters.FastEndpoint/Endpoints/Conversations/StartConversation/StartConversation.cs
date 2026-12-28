namespace ReWorn.Adapters.FastEndpoint.Endpoints.Conversations.StartConversation;

public record StartConversationEndpointRequest(Guid ProductId);

public class StartConversation(IConversationService conversationService) : Endpoint<StartConversationEndpointRequest>
{
    public override void Configure()
    {
        Post("/api/v1/conversations");
        Summary(s => { s.Summary = "Start a conversation about a product."; });
    }

    public override async Task HandleAsync(StartConversationEndpointRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var buyerId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var result = await conversationService.StartConversationAsync(buyerId, req.ProductId, ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.OkAsync(new { conversationId = result.Value }, ct);
    }
}
