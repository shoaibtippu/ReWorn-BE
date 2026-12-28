namespace ReWorn.Adapters.FastEndpoint.Endpoints.Account.GetPublicProfile;

public record GetPublicProfileEndpointRequest(string Username);

public class GetPublicProfile(IUserProfileRepository userProfileRepository, UserManager<IdentityUser> userManager)
    : Endpoint<GetPublicProfileEndpointRequest>
{
    public override void Configure()
    {
        Get("/api/v1/account/profile/by-username/{Username}");
        AllowAnonymous();
        Summary(s => { s.Summary = "Get a user's public profile by username."; });
    }

    public override async Task HandleAsync(GetPublicProfileEndpointRequest req, CancellationToken ct)
    {
        var profile = await userProfileRepository.FindByUsernameAsync(req.Username, ct);
        if (profile is null)
        {
            HttpContext.Response.StatusCode = 404;
            await HttpContext.Response.WriteAsync("User not found.", ct);
            return;
        }

        var identity = await userManager.FindByIdAsync(profile.UserIdentityId);
        var roles = identity is not null
            ? (await userManager.GetRolesAsync(identity)).ToList()
            : new List<string>();

        await Send.OkAsync(new UserProfileResponse(
            profile.Id, identity?.Email ?? "", profile.DisplayName, profile.Username,
            profile.Bio, profile.ImageUrl, identity?.PhoneNumber,
            profile.City, profile.IsVerifiedSeller, roles), ct);
    }
}
