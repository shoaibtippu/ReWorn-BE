namespace ReWorn.Application.Ports.Out.Persistence.RepositoryContracts;

public record AdminStats(int TotalUsers, int TotalSellers, int TotalListings, int ActiveListings, int SoldProducts, int PendingReports);

public interface IAdminRepository
{
    Task<AdminStats> GetStatsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<(Guid Id, string Email, string? DisplayName, bool IsVerifiedSeller, bool IsSuspended, DateTime CreatedAt)>> GetUsersAsync(string? search, CancellationToken ct = default);
    Task<bool> ResolveReportAsync(Guid reportId, string adminNotes, CancellationToken ct = default);
    Task CreateReportAsync(Report report, CancellationToken ct = default);
}
