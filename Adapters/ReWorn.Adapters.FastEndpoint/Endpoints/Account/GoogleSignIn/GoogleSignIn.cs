using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;

namespace ReWorn.Adapters.FastEndpoint.Endpoints.Account.GoogleSignIn;

public record GoogleSignInEndpointRequest(string AccessToken);

file record GoogleUserInfo(
    [property: JsonPropertyName("sub")]     string Sub,
    [property: JsonPropertyName("email")]   string Email,
    [property: JsonPropertyName("name")]    string? Name,
    [property: JsonPropertyName("picture")] string? Picture,
    [property: JsonPropertyName("email_verified")] bool EmailVerified);

public class GoogleSignIn(
    IAccountService accountService,
    IHttpClientFactory httpClientFactory,
    ILogger<GoogleSignIn> logger)
    : Endpoint<GoogleSignInEndpointRequest>
{
    public override void Configure()
    {
        Post("/api/v1/account/google-signin");
        AllowAnonymous();
        Summary(s => { s.Summary = "Sign in or sign up using a Google OAuth2 access token."; });
    }

    public override async Task HandleAsync(GoogleSignInEndpointRequest req, CancellationToken ct)
    {
        var http = httpClientFactory.CreateClient("Google");
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", req.AccessToken);

        HttpResponseMessage response;
        try
        {
            response = await http.GetAsync("https://www.googleapis.com/oauth2/v3/userinfo", ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to contact Google userinfo endpoint");
            await Send.ResponseAsync("Google sign-in unavailable. Please try again.", 500, ct);
            return;
        }

        if (!response.IsSuccessStatusCode)
        {
            logger.LogWarning("Google userinfo returned {StatusCode}", (int)response.StatusCode);
            await Send.ResponseAsync("Invalid or expired Google token.", 401, ct);
            return;
        }

        GoogleUserInfo? userInfo;
        try
        {
            userInfo = await response.Content.ReadFromJsonAsync<GoogleUserInfo>(ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to parse Google userinfo response");
            await Send.ResponseAsync("Google sign-in unavailable.", 500, ct);
            return;
        }

        if (userInfo is null || string.IsNullOrEmpty(userInfo.Email))
        {
            await Send.ResponseAsync("Could not retrieve email from Google.", 400, ct);
            return;
        }

        var result = await accountService.GoogleSignInAsync(
            userInfo.Email, userInfo.Name ?? userInfo.Email, userInfo.Sub, userInfo.Picture, ct);

        if (!result.IsSuccess)
        {
            logger.LogWarning("GoogleSignInAsync failed: {Error}", result.Error!.Message);
            await Send.ResponseAsync(result.Error!.Message, result.Error.Code, ct);
            return;
        }

        await Send.OkAsync(result.Value!, ct);
    }
}
