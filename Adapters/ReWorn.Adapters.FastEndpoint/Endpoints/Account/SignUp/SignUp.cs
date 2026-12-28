namespace ReWorn.Adapters.FastEndpoint.Endpoints.Account.SignUp;

public class SignUp(IAccountService accountService) : Endpoint<SignUpEndpointRequest>
{
    public override void Configure()
    {
        Post("/api/v1/account/signup");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Register a new user account.";
            s.Response(201, "Account created successfully");
            s.Response(400, "Validation error");
            s.Response(409, "Email already in use");
        });
    }

    public override async Task HandleAsync(SignUpEndpointRequest req, CancellationToken ct)
    {
        var result = await accountService.SignUpAsync(
            new SignUpRequest(req.Email, req.Password, req.FullName, req.City, req.PhoneNumber), ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.CreatedAtAsync("/api/v1/account/profile", null, null, cancellation: ct);
    }
}
