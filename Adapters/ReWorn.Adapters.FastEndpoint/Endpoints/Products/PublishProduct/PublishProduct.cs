namespace ReWorn.Adapters.FastEndpoint.Endpoints.Products.PublishProduct;

public record PublishProductEndpointRequest(Guid Id);

public class PublishProduct(IProductService productService) : Endpoint<PublishProductEndpointRequest>
{
    public override void Configure()
    {
        Post("/api/v1/products/{Id}/publish");
        Roles(nameof(SystemRole.Buyer), nameof(SystemRole.Seller));
        Summary(s => { s.Summary = "Publish a draft product listing to make it active."; });
    }

    public override async Task HandleAsync(PublishProductEndpointRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var sellerId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var result = await productService.PublishProductAsync(req.Id, sellerId, ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
