namespace ReWorn.Adapters.FastEndpoint.Endpoints.Offers.GetReceivedOffers;

public class GetReceivedOffers(IOfferService offerService) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Get("/api/v1/offers/received");
        Summary(s => { s.Summary = "Get all offers received on the current user's listings."; });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var result = await offerService.GetSellerOffersAsync(userId, ct);
        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.OkAsync(result.Value!, ct);
    }
}
