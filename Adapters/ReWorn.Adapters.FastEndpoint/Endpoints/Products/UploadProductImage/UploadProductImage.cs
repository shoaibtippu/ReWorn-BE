namespace ReWorn.Adapters.FastEndpoint.Endpoints.Products.UploadProductImage;

public record UploadProductImageEndpointRequest(Guid Id);

public class UploadProductImage(IProductService productService) : Endpoint<UploadProductImageEndpointRequest>
{
    public override void Configure()
    {
        Post("/api/v1/products/{Id}/images");
        AllowFileUploads();
        Summary(s => { s.Summary = "Upload an image for a product listing."; });
    }

    public override async Task HandleAsync(UploadProductImageEndpointRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var sellerId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        if (!Files.Any())
        {
            await Send.ResponseAsync("No file uploaded.", 400, ct);
            return;
        }

        var file = Files.First();
        var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/webp" };
        if (!allowedTypes.Contains(file.ContentType.ToLower()))
        {
            await Send.ResponseAsync("Only JPEG, PNG and WebP images are allowed.", 400, ct);
            return;
        }

        if (file.Length > 10 * 1024 * 1024)
        {
            await Send.ResponseAsync("Image must be under 10 MB.", 400, ct);
            return;
        }

        await using var stream = file.OpenReadStream();
        var result = await productService.UploadProductImageAsync(
            req.Id, sellerId, stream, file.FileName, file.ContentType, ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.OkAsync(result.Value!, ct);
    }
}
