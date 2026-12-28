namespace ReWorn.Adapters.FastEndpoint.Endpoints.Products.GetProducts;

public class GetProductsRequest
{
    public string? Search { get; set; }
    public Guid? CategoryId { get; set; }
    public List<Guid>? BrandIds { get; set; }
    public string? Condition { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? City { get; set; }
    public bool? IsNegotiable { get; set; }
    public string? SortBy { get; set; }
    public bool SortAscending { get; set; } = false;
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public Guid? SellerId { get; set; }
}

public class GetProducts(IProductService productService) : Endpoint<GetProductsRequest>
{
    public override void Configure()
    {
        Get("/api/v1/products");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Get paginated product listings with filters.";
            s.Response(200, "Products retrieved");
        });
    }

    public override async Task HandleAsync(GetProductsRequest req, CancellationToken ct)
    {
        ProductCondition? condition = null;
        if (req.Condition is not null && System.Enum.TryParse<ProductCondition>(req.Condition, out var parsedCondition))
            condition = parsedCondition;

        var filter = new ProductFilterRequest(
            req.Search, req.CategoryId, req.BrandIds, condition,
            req.MinPrice, req.MaxPrice, req.City, req.IsNegotiable,
            req.SortBy, req.SortAscending, req.PageNumber, req.PageSize, req.SellerId);

        var result = await productService.GetProductsAsync(filter, ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.OkAsync(result.Value!, ct);
    }
}
