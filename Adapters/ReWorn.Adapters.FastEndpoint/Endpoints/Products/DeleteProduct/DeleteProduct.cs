namespace ReWorn.Adapters.FastEndpoint.Endpoints.Products.DeleteProduct;

public record DeleteProductEndpointRequest(Guid Id);

public class DeleteProduct(IProductService productService) : Endpoint<DeleteProductEndpointRequest>
{
    public override void Configure()
    {
        Delete("/api/v1/products/{Id}");
        Roles(nameof(SystemRole.Buyer), nameof(SystemRole.Seller));
        Summary(s => { s.Summary = "Delete a product listing."; });
    }

    public override async Task HandleAsync(DeleteProductEndpointRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var sellerId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var result = await productService.DeleteProductAsync(req.Id, sellerId, ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
