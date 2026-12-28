using System.Security.Claims;

namespace ReWorn.Adapters.FastEndpoint.Endpoints.Account.ChangePassword;

public record ChangePasswordEndpointRequest(string CurrentPassword, string NewPassword);

public class ChangePassword(IAccountService accountService) : Endpoint<ChangePasswordEndpointRequest>
{
    public override void Configure()
    {
        Post("/api/v1/account/change-password");
        Summary(s => { s.Summary = "Change the current user's password."; });
    }

    public override async Task HandleAsync(ChangePasswordEndpointRequest req, CancellationToken ct)
    {
        var identityId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var result = await accountService.ChangePasswordAsync(identityId,
            new ChangePasswordRequest(req.CurrentPassword, req.NewPassword), ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
