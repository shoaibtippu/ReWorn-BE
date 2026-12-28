using ReWorn.Common.Models;
using ReWorn.Common.Results;

namespace ReWorn.Application.Ports.In.Categories;

public record CategoryResponse(Guid Id, string Name, string? Slug, string? ImageUrl, Guid? ParentCategoryId, List<CategoryResponse> SubCategories);
public record CreateCategoryRequest(string Name, string? Slug, string? Description, string? ImageUrl, Guid? ParentCategoryId);

public interface ICategoryService
{
    Task<Result<IReadOnlyList<CategoryResponse>>> GetCategoriesAsync(CancellationToken ct = default);
    Task<Result<CategoryResponse>> GetCategoryByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<Guid>> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken ct = default);
    Task<Result> UpdateCategoryAsync(Guid id, CreateCategoryRequest request, CancellationToken ct = default);
    Task<Result> DeleteCategoryAsync(Guid id, CancellationToken ct = default);
}
