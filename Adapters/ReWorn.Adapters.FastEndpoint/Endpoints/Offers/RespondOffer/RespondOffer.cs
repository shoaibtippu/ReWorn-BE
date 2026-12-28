namespace ReWorn.Adapters.FastEndpoint.Endpoints.Offers.RespondOffer;

public record RespondOfferEndpointRequest(Guid Id, string Action, decimal? CounterAmount, string? CounterMessage);

public class RespondOffer(IOfferService offerService) : Endpoint<RespondOfferEndpointRequest>
{
    public override void Configure()
    {
        Post("/api/v1/offers/{Id}/respond");
        Summary(s => { s.Summary = "Accept, reject, or counter an offer. Action: accept | reject | counter."; });
    }

    public override async Task HandleAsync(RespondOfferEndpointRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        var action = req.Action.ToLower();

        if (action == "accept")
        {
            var r = await offerService.AcceptOfferAsync(req.Id, userId, ct);
            if (!r.IsSuccess) { await Send.ResponseAsync(r.Error!.Message, r.Error.Code, ct); return; }
        }
        else if (action == "reject")
        {
            var r = await offerService.RejectOfferAsync(req.Id, userId, ct);
            if (!r.IsSuccess) { await Send.ResponseAsync(r.Error!.Message, r.Error.Code, ct); return; }
        }
        else if (action == "counter")
        {
            if (!req.CounterAmount.HasValue)
            {
                await Send.ResponseAsync("CounterAmount is required for a counter offer.", 400, ct);
                return;
            }
            var r = await offerService.CounterOfferAsync(req.Id, userId, new CounterOfferRequest(req.CounterAmount.Value, req.CounterMessage), ct);
            if (!r.IsSuccess) { await Send.ResponseAsync(r.Error!.Message, r.Error.Code, ct); return; }
        }
        else
        {
            await Send.ResponseAsync("Invalid action. Use: accept | reject | counter", 400, ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
