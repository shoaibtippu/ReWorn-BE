namespace ReWorn.Adapters.FastEndpoint.Endpoints.Wishlist.AddToWishlist;

public record WishlistEndpointRequest(Guid ProductId);

public class AddToWishlist(IWishlistService wishlistService) : Endpoint<WishlistEndpointRequest>
{
    public override void Configure()
    {
        Post("/api/v1/wishlist");
        Summary(s => { s.Summary = "Add a product to the current user's wishlist."; });
    }

    public override async Task HandleAsync(WishlistEndpointRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var result = await wishlistService.AddToWishlistAsync(userId, req.ProductId, ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
