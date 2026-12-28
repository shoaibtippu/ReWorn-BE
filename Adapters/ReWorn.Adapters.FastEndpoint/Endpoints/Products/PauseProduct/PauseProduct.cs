namespace ReWorn.Adapters.FastEndpoint.Endpoints.Products.PauseProduct;

public record PauseProductEndpointRequest(Guid Id);

public class PauseProduct(IProductService productService) : Endpoint<PauseProductEndpointRequest>
{
    public override void Configure()
    {
        Post("/api/v1/products/{Id}/pause");
        Summary(s => { s.Summary = "Pause an active listing (sets status to Paused)."; });
    }

    public override async Task HandleAsync(PauseProductEndpointRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var result = await productService.PauseProductAsync(req.Id, userId, ct);
        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
