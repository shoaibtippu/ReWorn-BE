namespace ReWorn.Adapters.FastEndpoint.Endpoints.Reports.SubmitReport;

public record SubmitReportEndpointRequest(
    string Reason,
    string? Details,
    Guid? ProductId,
    Guid? UserId);

public class SubmitReport(IAdminService adminService) : Endpoint<SubmitReportEndpointRequest>
{
    public override void Configure()
    {
        Post("/api/v1/reports");
        Summary(s => { s.Summary = "Submit a report for a product or user."; });
    }

    public override async Task HandleAsync(SubmitReportEndpointRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirst("userId")?.Value;
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        if (string.IsNullOrWhiteSpace(req.Reason))
        {
            await Send.ResponseAsync("Reason is required.", 400, ct);
            return;
        }

        var result = await adminService.SubmitReportAsync(userId, req.Reason, req.Details, req.ProductId, req.UserId, ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        HttpContext.Response.StatusCode = 201;
        await Send.OkAsync(new { reportId = result.Value }, ct);
    }
}
