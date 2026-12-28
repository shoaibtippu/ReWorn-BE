namespace ReWorn.Adapters.FastEndpoint.Endpoints.Brands.GetBrands;

public class GetBrands(IBrandRepository brandRepository) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Get("/api/v1/brands");
        AllowAnonymous();
        Summary(s => { s.Summary = "Get all active brands."; });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var brands = await brandRepository.GetAllActiveAsync(ct);
        var response = brands.Select(b => new { b.Id, b.Name, b.Slug, b.LogoUrl }).ToList();
        await Send.OkAsync(response, ct);
    }
}
