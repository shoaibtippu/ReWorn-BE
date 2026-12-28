namespace ReWorn.Adapters.FastEndpoint.Endpoints.Admin.RemoveProduct;

public class RemoveProductEndpointRequest
{
    public Guid Id { get; set; }
    public string Reason { get; set; } = "Removed by admin.";
}

public class RemoveProduct(IAdminService adminService) : Endpoint<RemoveProductEndpointRequest>
{
    public override void Configure()
    {
        Delete("/api/v1/admin/products/{Id}");
        Roles(nameof(SystemRole.Admin));
        Summary(s => { s.Summary = "Remove a product listing (admin only)."; });
    }

    public override async Task HandleAsync(RemoveProductEndpointRequest req, CancellationToken ct)
    {
        var result = await adminService.RemoveProductAsync(req.Id, req.Reason, ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
