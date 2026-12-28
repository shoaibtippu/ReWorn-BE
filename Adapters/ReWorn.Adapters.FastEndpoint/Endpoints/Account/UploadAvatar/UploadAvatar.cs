using System.Security.Claims;

namespace ReWorn.Adapters.FastEndpoint.Endpoints.Account.UploadAvatar;

public class UploadAvatar(IAccountService accountService) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Post("/api/v1/account/profile/avatar");
        AllowFileUploads();
        Summary(s =>
        {
            s.Summary = "Upload or replace the current user's profile picture.";
            s.Response(200, "Avatar uploaded, returns { imageUrl }");
            s.Response(400, "No file provided");
            s.Response(401, "Unauthorized");
        });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var identityId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var userIdStr  = User.FindFirstValue("userId");

        if (identityId is null || !Guid.TryParse(userIdStr, out var userId))
        {
            await Send.UnauthorizedAsync(ct);
            return;
        }

        if (!Files.Any())
        {
            HttpContext.Response.StatusCode = 400;
            await HttpContext.Response.WriteAsync("No file provided.", ct);
            return;
        }

        var file = Files.First();
        await using var stream = file.OpenReadStream();

        var result = await accountService.UploadProfileAvatarAsync(
            userId, identityId, stream, file.FileName, file.ContentType, ct);

        if (!result.IsSuccess)
        {
            HttpContext.Response.StatusCode = result.Error!.Code;
            await HttpContext.Response.WriteAsync(result.Error.Message, ct);
            return;
        }

        await Send.OkAsync(new { imageUrl = result.Value }, ct);
    }
}
