using ReWorn.Common.Models;
using ReWorn.Common.Results;

namespace ReWorn.Application.Ports.In.Account;

public record LoginRequest(string Email, string Password);
public record LoginResponse(string AccessToken, string Email, Guid UserId);

public record SignUpRequest(string Email, string Password, string FullName, string? City, string? PhoneNumber);

public record ForgotPasswordRequest(string Email);
public record ResetPasswordRequest(string Email, string Token, string NewPassword);
public record ChangePasswordRequest(string CurrentPassword, string NewPassword);

public record UpdateProfileRequest(string? DisplayName, string? Bio, string? City, string? PhoneNumber, string? ImageUrl);

public record GoogleSignInRequest(string IdToken);

public record UserProfileResponse(
    Guid UserId,
    string Email,
    string? DisplayName,
    string? Username,
    string? Bio,
    string? ImageUrl,
    string? PhoneNumber,
    string? City,
    bool IsVerifiedSeller,
    List<string> Roles);

public interface IAccountService
{
    Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<Result> SignUpAsync(SignUpRequest request, CancellationToken ct = default);
    Task<Result> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken ct = default);
    Task<Result> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken ct = default);
    Task<Result<UserProfileResponse>> GetProfileAsync(string userIdentityId, CancellationToken ct = default);
    Task<Result> UpdateProfileAsync(string userIdentityId, UpdateProfileRequest request, CancellationToken ct = default);
    Task<Result> ChangePasswordAsync(string userIdentityId, ChangePasswordRequest request, CancellationToken ct = default);
    Task<Result<LoginResponse>> GoogleSignInAsync(string googleEmail, string? googleDisplayName, string googleId, string? googlePictureUrl, CancellationToken ct = default);
    Task<Result<string>> UploadProfileAvatarAsync(Guid userId, string userIdentityId, Stream imageStream, string fileName, string contentType, CancellationToken ct = default);
}
