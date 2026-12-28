namespace ReWorn.Adapters.FastEndpoint.Endpoints.Categories.GetCategories;

public class GetCategories(ICategoryService categoryService) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Get("/api/v1/categories");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Get all product categories.";
            s.Response(200, "Categories retrieved");
        });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var result = await categoryService.GetCategoriesAsync(ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.OkAsync(result.Value!, ct);
    }
}