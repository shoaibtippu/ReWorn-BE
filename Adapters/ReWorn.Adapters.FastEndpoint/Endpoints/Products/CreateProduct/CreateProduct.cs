namespace ReWorn.Adapters.FastEndpoint.Endpoints.Products.CreateProduct;

public record CreateProductEndpointRequest(
    string Title,
    string? Description,
    decimal Price,
    decimal? OriginalPrice,
    bool IsNegotiable,
    decimal? MinAcceptablePrice,
    string Condition,
    string? Size,
    string? Color,
    string? Measurements,
    string? Defects,
    string? City,
    Guid CategoryId,
    Guid? BrandId);

public class CreateProduct(IProductService productService) : Endpoint<CreateProductEndpointRequest>
{
    public override void Configure()
    {
        Post("/api/v1/products");
        Roles(nameof(SystemRole.Buyer), nameof(SystemRole.Seller));
        Summary(s => { s.Summary = "Create a new product listing."; });
    }

    public override async Task HandleAsync(CreateProductEndpointRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var sellerId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        if (!System.Enum.TryParse<ProductCondition>(req.Condition, out var condition))
        {
            await Send.ResponseAsync("Invalid condition value.", 400, ct);
            return;
        }

        var result = await productService.CreateProductAsync(sellerId,
            new CreateProductRequest(req.Title, req.Description, req.Price, req.OriginalPrice,
                req.IsNegotiable, req.MinAcceptablePrice, condition, req.Size, req.Color,
                req.Measurements, req.Defects, req.City, req.CategoryId, req.BrandId), ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.CreatedAtAsync("/api/v1/products/" + result.Value, null, new { id = result.Value }, cancellation: ct);
    }
}
