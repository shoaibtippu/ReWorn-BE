namespace ReWorn.Adapters.FastEndpoint.Endpoints.Admin.ResolveReport;

public record ResolveReportEndpointRequest(Guid Id, string AdminNotes);

public class ResolveReport(IAdminService adminService) : Endpoint<ResolveReportEndpointRequest>
{
    public override void Configure()
    {
        Post("/api/v1/admin/reports/{Id}/resolve");
        Roles(nameof(SystemRole.Admin));
        Summary(s => { s.Summary = "Resolve a user report (admin only)."; });
    }

    public override async Task HandleAsync(ResolveReportEndpointRequest req, CancellationToken ct)
    {
        var result = await adminService.ResolveReportAsync(req.Id, req.AdminNotes, ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
