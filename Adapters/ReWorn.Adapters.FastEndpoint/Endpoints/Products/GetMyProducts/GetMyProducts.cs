namespace ReWorn.Adapters.FastEndpoint.Endpoints.Products.GetMyProducts;

public class GetMyProducts(IProductService productService) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Get("/api/v1/products/my");
        Summary(s => { s.Summary = "Get the current seller's product listings."; });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var sellerId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var result = await productService.GetSellerProductsAsync(sellerId, ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.OkAsync(result.Value!, ct);
    }
}
