namespace ReWorn.Adapters.FastEndpoint.Endpoints.Products.GetProductById;

public record GetProductByIdRequest(Guid Id);

public class GetProductById(IProductService productService) : Endpoint<GetProductByIdRequest, ProductDetailResponse>
{
    public override void Configure()
    {
        Get("/api/v1/products/{Id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Get product details by ID.";
            s.Response<ProductDetailResponse>(200, "Product found");
            s.Response(404, "Product not found");
        });
    }

    public override async Task HandleAsync(GetProductByIdRequest req, CancellationToken ct)
    {
        var result = await productService.GetProductByIdAsync(req.Id, ct);

        if (!result.IsSuccess)
        {
            HttpContext.Response.StatusCode = result.Error!.Code;
            await HttpContext.Response.WriteAsync(result.Error.Message, ct);
            return;
        }

        await Send.OkAsync(result.Value!, ct);
    }
}
