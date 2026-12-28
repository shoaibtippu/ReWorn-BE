namespace ReWorn.Adapters.FastEndpoint.Endpoints.Products.UpdateProduct;

public record UpdateProductEndpointRequest(
    Guid Id,
    string? Title,
    string? Description,
    decimal? Price,
    bool? IsNegotiable,
    decimal? MinAcceptablePrice,
    string? Condition,
    string? Size,
    string? Color,
    string? Measurements,
    string? Defects,
    string? City);

public class UpdateProduct(IProductService productService) : Endpoint<UpdateProductEndpointRequest>
{
    public override void Configure()
    {
        Put("/api/v1/products/{Id}");
        Roles(nameof(SystemRole.Buyer), nameof(SystemRole.Seller));
        Summary(s => { s.Summary = "Update an existing product listing."; });
    }

    public override async Task HandleAsync(UpdateProductEndpointRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var sellerId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        ProductCondition? condition = null;
        if (req.Condition is not null && System.Enum.TryParse<ProductCondition>(req.Condition, out var parsed))
            condition = parsed;

        var result = await productService.UpdateProductAsync(req.Id, sellerId,
            new UpdateProductRequest(req.Title, req.Description, req.Price, req.IsNegotiable,
                req.MinAcceptablePrice, condition, req.Size, req.Color, req.Measurements, req.Defects, req.City), ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
