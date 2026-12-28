namespace ReWorn.Adapters.FastEndpoint.Endpoints.Admin.ManageUser;

public record ManageUserEndpointRequest(Guid UserId, string Action);

public class ManageUser(IAdminService adminService) : Endpoint<ManageUserEndpointRequest>
{
    public override void Configure()
    {
        Post("/api/v1/admin/users/{UserId}/action");
        Roles(nameof(SystemRole.Admin));
        Summary(s => { s.Summary = "Perform an admin action on a user. Action: suspend | unsuspend | verify-seller"; });
    }

    public override async Task HandleAsync(ManageUserEndpointRequest req, CancellationToken ct)
    {
        var action = req.Action.ToLower();

        var result = action switch
        {
            "suspend" => await adminService.SuspendUserAsync(req.UserId, ct),
            "unsuspend" => await adminService.UnsuspendUserAsync(req.UserId, ct),
            "verify-seller" => await adminService.VerifySellerAsync(req.UserId, ct),
            _ => Result.Failure(Error.Validation("Invalid action. Use: suspend | unsuspend | verify-seller"))
        };

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
