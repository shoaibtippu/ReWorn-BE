namespace ReWorn.Adapters.FastEndpoint.Endpoints.Admin.GetUsers;

public class GetUsersEndpointRequest
{
    public string? Search { get; set; }
}

public class GetUsers(IAdminService adminService) : Endpoint<GetUsersEndpointRequest>
{
    public override void Configure()
    {
        Get("/api/v1/admin/users");
        Roles(nameof(SystemRole.Admin));
        Summary(s => { s.Summary = "Get all users with optional search (admin only)."; });
    }

    public override async Task HandleAsync(GetUsersEndpointRequest req, CancellationToken ct)
    {
        var result = await adminService.GetUsersAsync(req.Search, ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.OkAsync(result.Value!, ct);
    }
}
