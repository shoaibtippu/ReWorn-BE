namespace ReWorn.Adapters.FastEndpoint.Endpoints.Offers.GetOffers;

public class GetOffersEndpointRequest
{
    public Guid? ProductId { get; set; }
}

public class GetOffers(IOfferService offerService) : Endpoint<GetOffersEndpointRequest>
{
    public override void Configure()
    {
        Get("/api/v1/offers");
        Summary(s =>
        {
            s.Summary = "Get offers. With ?productId= returns offers on that product (seller). Without returns buyer's own offers.";
        });
    }

    public override async Task HandleAsync(GetOffersEndpointRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        if (req.ProductId.HasValue)
        {
            var result = await offerService.GetOffersForProductAsync(req.ProductId.Value, userId, ct);
            if (!result.IsSuccess)
            {
                await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
                return;
            }
            await Send.OkAsync(result.Value!, ct);
        }
        else
        {
            var result = await offerService.GetBuyerOffersAsync(userId, ct);
            if (!result.IsSuccess)
            {
                await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
                return;
            }
            await Send.OkAsync(result.Value!, ct);
        }
    }
}
