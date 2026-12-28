namespace ReWorn.Application.Services;

public class AdminService(
    IUserProfileRepository userProfileRepository,
    IProductRepository productRepository,
    IAdminRepository adminRepository,
    UserManager<IdentityUser> userManager) : IAdminService
{
    public async Task<Result<AdminStatsResponse>> GetStatsAsync(CancellationToken ct = default)
    {
        var stats = await adminRepository.GetStatsAsync(ct);
        return Result.Success(new AdminStatsResponse(
            stats.TotalUsers, stats.TotalSellers, stats.TotalListings,
            stats.ActiveListings, stats.SoldProducts, stats.PendingReports));
    }

    public async Task<Result<IReadOnlyList<AdminUserResponse>>> GetUsersAsync(string? search, CancellationToken ct = default)
    {
        var users = await adminRepository.GetUsersAsync(search, ct);

        var result = new List<AdminUserResponse>();
        foreach (var (id, email, displayName, isVerified, isSuspended, createdAt) in users)
        {
            var profile = await userProfileRepository.FindByIdAsync(id, ct);
            if (profile is null) continue;

            var identity = await userManager.FindByIdAsync(profile.UserIdentityId);
            var roles = identity is not null
                ? (await userManager.GetRolesAsync(identity)).ToList()
                : new List<string>();

            result.Add(new AdminUserResponse(id, email, displayName, isVerified, isSuspended, roles, createdAt));
        }

        return Result.Success<IReadOnlyList<AdminUserResponse>>(result);
    }

    public async Task<Result> SuspendUserAsync(Guid userId, CancellationToken ct = default)
    {
        var profile = await userProfileRepository.FindByIdAsync(userId, ct);
        if (profile is null)
            return Result.Failure(Error.NotFound("User not found."));

        profile.IsSuspended = true;
        await userProfileRepository.UpdateAsync(profile, ct);
        return Result.Success();
    }

    public async Task<Result> UnsuspendUserAsync(Guid userId, CancellationToken ct = default)
    {
        var profile = await userProfileRepository.FindByIdAsync(userId, ct);
        if (profile is null)
            return Result.Failure(Error.NotFound("User not found."));

        profile.IsSuspended = false;
        await userProfileRepository.UpdateAsync(profile, ct);
        return Result.Success();
    }

    public async Task<Result> VerifySellerAsync(Guid userId, CancellationToken ct = default)
    {
        var profile = await userProfileRepository.FindByIdAsync(userId, ct);
        if (profile is null)
            return Result.Failure(Error.NotFound("User not found."));

        profile.IsVerifiedSeller = true;
        await userProfileRepository.UpdateAsync(profile, ct);

        var identity = await userManager.FindByIdAsync(profile.UserIdentityId);
        if (identity is not null && !await userManager.IsInRoleAsync(identity, SystemRole.Seller.ToString()))
            await userManager.AddToRoleAsync(identity, SystemRole.Seller.ToString());

        return Result.Success();
    }

    public async Task<Result> RemoveProductAsync(Guid productId, string reason, CancellationToken ct = default)
    {
        var product = await productRepository.GetByIdAsync(productId, ct);
        if (product is null)
            return Result.Failure(Error.NotFound("Product not found."));

        await productRepository.DeleteAsync(product, ct);
        return Result.Success();
    }

    public async Task<Result> ResolveReportAsync(Guid reportId, string adminNotes, CancellationToken ct = default)
    {
        var resolved = await adminRepository.ResolveReportAsync(reportId, adminNotes, ct);
        return resolved
            ? Result.Success()
            : Result.Failure(Error.NotFound("Report not found."));
    }

    public async Task<Result<Guid>> SubmitReportAsync(Guid reportedByUserId, string reason, string? details, Guid? productId, Guid? userId, CancellationToken ct = default)
    {
        if (productId is null && userId is null)
            return Result.Failure<Guid>(Error.Validation("Must report either a product or a user."));

        var report = new Report
        {
            Id = Guid.NewGuid(),
            ReportedByUserId = reportedByUserId,
            Reason = reason,
            Details = details,
            ReportedProductId = productId,
            ReportedUserId = userId,
            IsResolved = false
        };

        await adminRepository.CreateReportAsync(report, ct);
        return Result.Success(report.Id);
    }
}
