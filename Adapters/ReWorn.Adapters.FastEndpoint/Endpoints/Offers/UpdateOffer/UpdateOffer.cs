namespace ReWorn.Adapters.FastEndpoint.Endpoints.Offers.UpdateOffer;

public record UpdateOfferEndpointRequest(Guid Id, decimal Amount, string? Message);

public class UpdateOffer(IOfferService offerService) : Endpoint<UpdateOfferEndpointRequest>
{
    public override void Configure()
    {
        Patch("/api/v1/offers/{Id}");
        Summary(s => { s.Summary = "Edit the amount or message of a pending offer (buyer only)."; });
    }

    public override async Task HandleAsync(UpdateOfferEndpointRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var result = await offerService.UpdateOfferAsync(req.Id, userId, req.Amount, req.Message, ct);
        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
