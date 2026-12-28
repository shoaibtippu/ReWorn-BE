using ReWorn.Application.Models;

namespace ReWorn.Application.Ports.Out.Persistence.RepositoryContracts;

public interface IBrandRepository
{
    Task<IReadOnlyList<Brand>> GetAllActiveAsync(CancellationToken ct = default);
    Task<Brand?> GetByIdAsync(Guid id, CancellationToken ct = default);
}
