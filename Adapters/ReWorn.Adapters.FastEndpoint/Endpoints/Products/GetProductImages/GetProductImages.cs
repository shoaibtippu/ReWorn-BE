namespace ReWorn.Adapters.FastEndpoint.Endpoints.Products.GetProductImages;

public record GetProductImagesEndpointRequest(Guid Id);

public class GetProductImages(IProductService productService) : Endpoint<GetProductImagesEndpointRequest>
{
    public override void Configure()
    {
        Get("/api/v1/products/{Id}/images");
        Summary(s => { s.Summary = "Get images for a product (seller only)."; });
    }

    public override async Task HandleAsync(GetProductImagesEndpointRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var sellerId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var result = await productService.GetProductImagesAsync(req.Id, sellerId, ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.OkAsync(result.Value!, ct);
    }
}
