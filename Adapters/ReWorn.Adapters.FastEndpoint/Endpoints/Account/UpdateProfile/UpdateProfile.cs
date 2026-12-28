using System.Security.Claims;

namespace ReWorn.Adapters.FastEndpoint.Endpoints.Account.UpdateProfile;

public record UpdateProfileEndpointRequest(string? DisplayName, string? Bio, string? City, string? PhoneNumber, string? ImageUrl);

public class UpdateProfile(IAccountService accountService) : Endpoint<UpdateProfileEndpointRequest>
{
    public override void Configure()
    {
        Put("/api/v1/account/profile");
        Summary(s => { s.Summary = "Update the current user's profile."; });
    }

    public override async Task HandleAsync(UpdateProfileEndpointRequest req, CancellationToken ct)
    {
        var identityId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var result = await accountService.UpdateProfileAsync(identityId,
            new UpdateProfileRequest(req.DisplayName, req.Bio, req.City, req.PhoneNumber, req.ImageUrl), ct);

        if (!result.IsSuccess)
        {
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
