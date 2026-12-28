namespace ReWorn.Adapters.FastEndpoint.Endpoints.Products.MarkAsSold;

public record MarkAsSoldEndpointRequest(Guid Id);

public class MarkAsSold(IProductService productService) : Endpoint<MarkAsSoldEndpointRequest>
{
    public override void Configure()
    {
        Post("/api/v1/products/{Id}/sold");
        Summary(s => { s.Summary = "Mark a listing as sold (sets status to Sold)."; });
    }

    public override async Task HandleAsync(MarkAsSoldEndpointRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var result = await productService.MarkAsSoldAsync(req.Id, userId, ct);
        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
