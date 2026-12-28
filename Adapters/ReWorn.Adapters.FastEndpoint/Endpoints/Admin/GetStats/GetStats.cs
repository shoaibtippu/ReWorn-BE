namespace ReWorn.Adapters.FastEndpoint.Endpoints.Admin.GetStats;

public class GetStats(IAdminService adminService) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Get("/api/v1/admin/stats");
        Roles(nameof(SystemRole.Admin));
        Summary(s => { s.Summary = "Get platform statistics (admin only)."; });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var result = await adminService.GetStatsAsync(ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.OkAsync(result.Value!, ct);
    }
}
