using System.Security.Claims;

namespace ReWorn.Adapters.FastEndpoint.Endpoints.Account.GetProfile;

public class GetProfile(IAccountService accountService) : EndpointWithoutRequest<UserProfileResponse>
{
    public override void Configure()
    {
        Get("/api/v1/account/profile");
        Summary(s =>
        {
            s.Summary = "Get the current user's profile.";
            s.Response<UserProfileResponse>(200, "Profile retrieved");
            s.Response(401, "Unauthorized");
        });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var identityId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var result = await accountService.GetProfileAsync(identityId, ct);

        if (!result.IsSuccess)
        {
            HttpContext.Response.StatusCode = result.Error!.Code;
            await HttpContext.Response.WriteAsync(result.Error.Message, ct);
            return;
        }

        await Send.OkAsync(result.Value!, ct);
    }
}
