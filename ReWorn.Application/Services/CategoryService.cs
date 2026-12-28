namespace ReWorn.Application.Services;

public class CategoryService(ICategoryRepository categoryRepository) : ICategoryService
{
    public async Task<Result<IReadOnlyList<CategoryResponse>>> GetCategoriesAsync(CancellationToken ct = default)
    {
        var categories = await categoryRepository.GetAllAsync(ct);
        var roots = categories
            .OrderBy(c => c.SortOrder)
            .Select(ToResponse)
            .ToList();

        return Result.Success<IReadOnlyList<CategoryResponse>>(roots);
    }

    public async Task<Result<CategoryResponse>> GetCategoryByIdAsync(Guid id, CancellationToken ct = default)
    {
        var category = await categoryRepository.GetByIdAsync(id, ct);
        if (category is null)
            return Result.Failure<CategoryResponse>(Error.NotFound("Category not found."));

        return Result.Success(ToResponse(category));
    }

    public async Task<Result<Guid>> CreateCategoryAsync(CreateCategoryRequest request, CancellationToken ct = default)
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Slug = request.Slug ?? request.Name.ToLower().Replace(" ", "-"),
            Description = request.Description,
            ImageUrl = request.ImageUrl,
            ParentCategoryId = request.ParentCategoryId,
            IsActive = true
        };

        var id = await categoryRepository.CreateAsync(category, ct);
        return Result.Success(id);
    }

    public async Task<Result> UpdateCategoryAsync(Guid id, CreateCategoryRequest request, CancellationToken ct = default)
    {
        var category = await categoryRepository.GetByIdAsync(id, ct);
        if (category is null)
            return Result.Failure(Error.NotFound("Category not found."));

        category.Name = request.Name;
        if (request.Slug is not null) category.Slug = request.Slug;
        if (request.Description is not null) category.Description = request.Description;
        if (request.ImageUrl is not null) category.ImageUrl = request.ImageUrl;
        if (request.ParentCategoryId.HasValue) category.ParentCategoryId = request.ParentCategoryId;

        await categoryRepository.UpdateAsync(category, ct);
        return Result.Success();
    }

    public async Task<Result> DeleteCategoryAsync(Guid id, CancellationToken ct = default)
    {
        var category = await categoryRepository.GetByIdAsync(id, ct);
        if (category is null)
            return Result.Failure(Error.NotFound("Category not found."));

        await categoryRepository.DeleteAsync(category, ct);
        return Result.Success();
    }

    private static CategoryResponse ToResponse(Category c) => new(
        c.Id, c.Name, c.Slug, c.ImageUrl, c.ParentCategoryId,
        c.SubCategories
           .OrderBy(x => x.SortOrder)
           .Select(ToResponse)
           .ToList());
}
