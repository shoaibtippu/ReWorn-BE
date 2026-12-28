namespace ReWorn.Adapters.FastEndpoint.Endpoints.Offers.WithdrawOffer;

public record WithdrawOfferEndpointRequest(Guid Id);

public class WithdrawOffer(IOfferService offerService) : Endpoint<WithdrawOfferEndpointRequest>
{
    public override void Configure()
    {
        Post("/api/v1/offers/{Id}/withdraw");
        Summary(s => { s.Summary = "Withdraw a pending offer (buyer only)."; });
    }

    public override async Task HandleAsync(WithdrawOfferEndpointRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var buyerId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var result = await offerService.WithdrawOfferAsync(req.Id, buyerId, ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
