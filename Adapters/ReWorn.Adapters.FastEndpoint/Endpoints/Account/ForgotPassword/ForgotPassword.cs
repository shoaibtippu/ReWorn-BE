namespace ReWorn.Adapters.FastEndpoint.Endpoints.Account.ForgotPassword;

public record ForgotPasswordEndpointRequest(string Email);

public class ForgotPassword(IAccountService accountService) : Endpoint<ForgotPasswordEndpointRequest>
{
    public override void Configure()
    {
        Post("/api/v1/account/forgot-password");
        AllowAnonymous();
        Summary(s => { s.Summary = "Request a password reset email."; });
    }

    public override async Task HandleAsync(ForgotPasswordEndpointRequest req, CancellationToken ct)
    {
        await accountService.ForgotPasswordAsync(new ForgotPasswordRequest(req.Email), ct);
        await Send.OkAsync(ct);
    }
}
