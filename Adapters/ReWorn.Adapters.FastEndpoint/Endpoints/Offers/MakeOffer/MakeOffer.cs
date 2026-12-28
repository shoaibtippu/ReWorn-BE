namespace ReWorn.Adapters.FastEndpoint.Endpoints.Offers.MakeOffer;

public record MakeOfferEndpointRequest(Guid ProductId, decimal Amount, string? Message);

public class MakeOffer(IOfferService offerService) : Endpoint<MakeOfferEndpointRequest>
{
    public override void Configure()
    {
        Post("/api/v1/offers");
        Summary(s => { s.Summary = "Make an offer on a product."; });
    }

    public override async Task HandleAsync(MakeOfferEndpointRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var buyerId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var result = await offerService.MakeOfferAsync(buyerId, new MakeOfferRequest(req.ProductId, req.Amount, req.Message), ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.CreatedAtAsync("/api/v1/offers/" + result.Value, null, null, cancellation: ct);
    }
}
