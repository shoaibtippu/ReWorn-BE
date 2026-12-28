namespace ReWorn.Adapters.FastEndpoint.Endpoints.Wishlist.GetWishlist;

public class GetWishlist(IWishlistService wishlistService) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Get("/api/v1/wishlist");
        Summary(s => { s.Summary = "Get the current user's wishlist."; });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var result = await wishlistService.GetWishlistAsync(userId, ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.OkAsync(result.Value!, ct);
    }
}
