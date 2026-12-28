using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ReWorn.Application.Configurations;

namespace ReWorn.Application.Services;

public class AccountService(
    IUserProfileRepository userProfileRepository,
    UserManager<IdentityUser> userManager,
    IOptions<JwtSettings> jwtOptions,
    IBlobStorageService blobStorageService) : IAccountService
{
    private readonly JwtSettings _jwt = jwtOptions.Value;

    public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var (identity, profile) = await userProfileRepository.FindByEmailAsync(request.Email, ct);

        if (identity is null || profile is null)
            return Result.Failure<LoginResponse>(Error.UnAuthorized("Invalid email or password."));

        var passwordValid = await userManager.CheckPasswordAsync(identity, request.Password);
        if (!passwordValid)
            return Result.Failure<LoginResponse>(Error.UnAuthorized("Invalid email or password."));

        var roles = await userManager.GetRolesAsync(identity);
        var token = GenerateJwt(identity, profile.Id, roles);

        return Result.Success(new LoginResponse(token, identity.Email!, profile.Id));
    }

    public async Task<Result> SignUpAsync(SignUpRequest request, CancellationToken ct = default)
    {
        var existing = await userManager.FindByEmailAsync(request.Email);
        if (existing is not null)
            return Result.Failure(Error.Conflict("An account with this email already exists."));

        var identity = new IdentityUser
        {
            UserName = request.Email,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber
        };

        var createResult = await userManager.CreateAsync(identity, request.Password);
        if (!createResult.Succeeded)
        {
            var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
            return Result.Failure(Error.Validation(errors));
        }

        await userManager.AddToRoleAsync(identity, SystemRole.Buyer.ToString());

        var profile = new UserProfile
        {
            Id = Guid.NewGuid(),
            UserIdentityId = identity.Id,
            DisplayName = request.FullName,
            Username = await GenerateUniqueUsernameAsync(request.FullName, ct),
            City = request.City,
        };

        await userProfileRepository.CreateAsync(profile, ct);

        return Result.Success();
    }

    public async Task<Result> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken ct = default)
    {
        var identity = await userManager.FindByEmailAsync(request.Email);
        if (identity is null) return Result.Success();

        var token = await userManager.GeneratePasswordResetTokenAsync(identity);
        Console.WriteLine($"[DEV] Password reset token for {request.Email}: {token}");

        return Result.Success();
    }

    public async Task<Result> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken ct = default)
    {
        var identity = await userManager.FindByEmailAsync(request.Email);
        if (identity is null)
            return Result.Failure(Error.NotFound("No account found with this email."));

        var resetResult = await userManager.ResetPasswordAsync(identity, request.Token, request.NewPassword);
        if (!resetResult.Succeeded)
        {
            var errors = string.Join(", ", resetResult.Errors.Select(e => e.Description));
            return Result.Failure(Error.Validation(errors));
        }

        return Result.Success();
    }

    public async Task<Result<UserProfileResponse>> GetProfileAsync(string userIdentityId, CancellationToken ct = default)
    {
        var (identity, profile) = await userProfileRepository.FindByIdentityIdAsync(userIdentityId, ct);

        if (identity is null || profile is null)
            return Result.Failure<UserProfileResponse>(Error.NotFound("User not found."));

        var roles = await userManager.GetRolesAsync(identity);

        return Result.Success(new UserProfileResponse(
            profile.Id, identity.Email!, profile.DisplayName, profile.Username,
            profile.Bio, profile.ImageUrl, identity.PhoneNumber,
            profile.City, profile.IsVerifiedSeller, roles.ToList()));
    }

    public async Task<Result> UpdateProfileAsync(string userIdentityId, UpdateProfileRequest request, CancellationToken ct = default)
    {
        var (identity, profile) = await userProfileRepository.FindByIdentityIdAsync(userIdentityId, ct);

        if (identity is null || profile is null)
            return Result.Failure(Error.NotFound("User not found."));

        if (request.PhoneNumber is not null)
        {
            identity.PhoneNumber = request.PhoneNumber;
            var updateIdentityResult = await userManager.UpdateAsync(identity);
            if (!updateIdentityResult.Succeeded)
            {
                var errors = string.Join(", ", updateIdentityResult.Errors.Select(e => e.Description));
                return Result.Failure(Error.Validation(errors));
            }
        }

        if (request.DisplayName is not null) profile.DisplayName = request.DisplayName;
        if (request.Bio is not null) profile.Bio = request.Bio;
        if (request.City is not null) profile.City = request.City;
        if (request.ImageUrl is not null) profile.ImageUrl = request.ImageUrl;

        await userProfileRepository.UpdateAsync(profile, ct);

        return Result.Success();
    }

    public async Task<Result> ChangePasswordAsync(string userIdentityId, ChangePasswordRequest request, CancellationToken ct = default)
    {
        var (identity, profile) = await userProfileRepository.FindByIdentityIdAsync(userIdentityId, ct);

        if (identity is null || profile is null)
            return Result.Failure(Error.NotFound("User not found."));

        var changeResult = await userManager.ChangePasswordAsync(identity, request.CurrentPassword, request.NewPassword);
        if (!changeResult.Succeeded)
        {
            var errors = string.Join(", ", changeResult.Errors.Select(e => e.Description));
            return Result.Failure(Error.Validation(errors));
        }

        return Result.Success();
    }

    public async Task<Result<LoginResponse>> GoogleSignInAsync(string googleEmail, string? googleDisplayName, string googleId, string? googlePictureUrl, CancellationToken ct = default)
    {
        try
        {
            var identity = await userManager.FindByEmailAsync(googleEmail);

            if (identity is null)
            {
                identity = new IdentityUser
                {
                    UserName = googleEmail,
                    Email = googleEmail,
                    EmailConfirmed = true,
                };

                var createResult = await userManager.CreateAsync(identity);
                if (!createResult.Succeeded)
                {
                    var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
                    return Result.Failure<LoginResponse>(Error.Validation(errors));
                }

                await userManager.AddToRoleAsync(identity, SystemRole.Buyer.ToString());

                var displayName = googleDisplayName ?? googleEmail.Split('@')[0];
                var profile = new UserProfile
                {
                    Id = Guid.NewGuid(),
                    UserIdentityId = identity.Id,
                    DisplayName = displayName,
                    Username = await GenerateUniqueUsernameAsync(displayName, ct),
                    ImageUrl = googlePictureUrl,
                };

                await userProfileRepository.CreateAsync(profile, ct);
            }

            var (_, existingProfile) = await userProfileRepository.FindByIdentityIdAsync(identity.Id, ct);
            if (existingProfile is null)
                return Result.Failure<LoginResponse>(Error.NotFound("Profile not found."));

            if (existingProfile.ImageUrl is null && googlePictureUrl is not null)
            {
                existingProfile.ImageUrl = googlePictureUrl;
                await userProfileRepository.UpdateAsync(existingProfile, ct);
            }

            var roles = await userManager.GetRolesAsync(identity);
            var token = GenerateJwt(identity, existingProfile.Id, roles);

            return Result.Success(new LoginResponse(token, identity.Email!, existingProfile.Id));
        }
        catch (Exception ex)
        {
            return Result.Failure<LoginResponse>(Error.Unexpected($"Google sign-in failed: {ex.Message}"));
        }
    }

    public async Task<Result<string>> UploadProfileAvatarAsync(Guid userId, string userIdentityId, Stream imageStream, string fileName, string contentType, CancellationToken ct = default)
    {
        var (_, profile) = await userProfileRepository.FindByIdentityIdAsync(userIdentityId, ct);
        if (profile is null)
            return Result.Failure<string>(Error.NotFound("User not found."));

        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        var blobName = $"{userId}/profile{ext}";
        var url = await blobStorageService.UploadAsync(imageStream, blobName, contentType, ct);

        profile.ImageUrl = url;
        await userProfileRepository.UpdateAsync(profile, ct);

        return Result.Success(url);
    }

    private async Task<string> GenerateUniqueUsernameAsync(string displayName, CancellationToken ct)
    {
        var base_ = new string(displayName.ToLower()
            .Where(c => char.IsLetterOrDigit(c) || c == '_')
            .ToArray());
        if (base_.Length < 3) base_ = base_.PadRight(3, '0');
        base_ = base_[..Math.Min(base_.Length, 20)];

        var candidate = base_;
        var suffix = 1;
        while (await userProfileRepository.FindByUsernameAsync(candidate, ct) is not null)
            candidate = $"{base_}{suffix++}";

        return candidate;
    }

    private string GenerateJwt(IdentityUser identity, Guid userId, IList<string> roles)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, identity.Id),
            new(JwtRegisteredClaimNames.Email, identity.Email!),
            new("userId", userId.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
