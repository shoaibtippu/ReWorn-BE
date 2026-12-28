namespace ReWorn.Adapters.FastEndpoint.Endpoints.Account.ResetPassword;

public record ResetPasswordEndpointRequest(string Email, string Token, string NewPassword);

public class ResetPassword(IAccountService accountService) : Endpoint<ResetPasswordEndpointRequest>
{
    public override void Configure()
    {
        Post("/api/v1/account/reset-password");
        AllowAnonymous();
        Summary(s => { s.Summary = "Reset user password using a token."; });
    }

    public override async Task HandleAsync(ResetPasswordEndpointRequest req, CancellationToken ct)
    {
        var result = await accountService.ResetPasswordAsync(
            new ResetPasswordRequest(req.Email, req.Token, req.NewPassword), ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.OkAsync(ct);
    }
}
