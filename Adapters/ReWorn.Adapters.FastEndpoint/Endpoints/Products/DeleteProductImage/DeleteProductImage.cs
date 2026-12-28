namespace ReWorn.Adapters.FastEndpoint.Endpoints.Products.DeleteProductImage;

public record DeleteProductImageEndpointRequest(Guid Id, Guid ImageId);

public class DeleteProductImage(IProductService productService) : Endpoint<DeleteProductImageEndpointRequest>
{
    public override void Configure()
    {
        Delete("/api/v1/products/{Id}/images/{ImageId}");
        Summary(s => { s.Summary = "Delete a product image."; });
    }

    public override async Task HandleAsync(DeleteProductImageEndpointRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var sellerId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var result = await productService.DeleteProductImageAsync(req.Id, req.ImageId, sellerId, ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
