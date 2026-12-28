namespace ReWorn.Adapters.FastEndpoint.Endpoints.Wishlist.RemoveFromWishlist;

public record RemoveFromWishlistEndpointRequest(Guid ProductId);

public class RemoveFromWishlist(IWishlistService wishlistService) : Endpoint<RemoveFromWishlistEndpointRequest>
{
    public override void Configure()
    {
        Delete("/api/v1/wishlist/{ProductId}");
        Summary(s => { s.Summary = "Remove a product from the current user's wishlist."; });
    }

    public override async Task HandleAsync(RemoveFromWishlistEndpointRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var result = await wishlistService.RemoveFromWishlistAsync(userId, req.ProductId, ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
