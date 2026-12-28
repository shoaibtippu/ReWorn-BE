using ReWorn.Common.Models;
using ReWorn.Common.Results;

namespace ReWorn.Application.Ports.In.Admin;

public record AdminStatsResponse(
    int TotalUsers,
    int TotalSellers,
    int TotalListings,
    int ActiveListings,
    int SoldProducts,
    int PendingReports);

public record AdminUserResponse(Guid Id, string Email, string? DisplayName, bool IsVerifiedSeller, bool IsSuspended, List<string> Roles, DateTime CreatedAt);

public interface IAdminService
{
    Task<Result<AdminStatsResponse>> GetStatsAsync(CancellationToken ct = default);
    Task<Result<IReadOnlyList<AdminUserResponse>>> GetUsersAsync(string? search, CancellationToken ct = default);
    Task<Result> SuspendUserAsync(Guid userId, CancellationToken ct = default);
    Task<Result> UnsuspendUserAsync(Guid userId, CancellationToken ct = default);
    Task<Result> VerifySellerAsync(Guid userId, CancellationToken ct = default);
    Task<Result> RemoveProductAsync(Guid productId, string reason, CancellationToken ct = default);
    Task<Result> ResolveReportAsync(Guid reportId, string adminNotes, CancellationToken ct = default);
    Task<Result<Guid>> SubmitReportAsync(Guid reportedByUserId, string reason, string? details, Guid? productId, Guid? userId, CancellationToken ct = default);
}
