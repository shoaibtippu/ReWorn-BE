using ReWorn.Application.Ports.Out.Storage;

namespace ReWorn.Application.Services;

public class ProductService(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository,
    IProductImageRepository productImageRepository,
    IBlobStorageService blobStorageService) : IProductService
{
    public async Task<Result<PagedResult<ProductSummaryResponse>>> GetProductsAsync(ProductFilterRequest filter, CancellationToken ct = default)
    {
        var (items, totalCount) = await productRepository.GetPagedAsync(
            filter.Search, filter.CategoryId, filter.BrandIds, filter.Condition,
            filter.MinPrice, filter.MaxPrice, filter.City, filter.IsNegotiable,
            filter.SortBy, filter.SortAscending, filter.PageNumber, filter.PageSize, filter.SellerId, ct);

        var responses = items.Select(ToSummary).ToList();

        return Result.Success(PagedResult<ProductSummaryResponse>.Success(
            responses, totalCount, filter.PageNumber, filter.PageSize));
    }

    public async Task<Result<ProductDetailResponse>> GetProductByIdAsync(Guid id, CancellationToken ct = default)
    {
        var product = await productRepository.GetByIdWithImagesAsync(id, ct);
        if (product is null)
            return Result.Failure<ProductDetailResponse>(Error.NotFound("Product not found."));

        await productRepository.IncrementViewCountAsync(id, ct);
        return Result.Success(ToDetail(product));
    }

    public async Task<Result<Guid>> CreateProductAsync(Guid sellerId, CreateProductRequest request, CancellationToken ct = default)
    {
        var category = await categoryRepository.GetByIdAsync(request.CategoryId, ct);
        if (category is null)
            return Result.Failure<Guid>(Error.NotFound("Category not found."));

        var product = new Product
        {
            Id = Guid.NewGuid(),
            SellerId = sellerId,
            Title = request.Title,
            Description = request.Description,
            Price = request.Price,
            OriginalPrice = request.OriginalPrice,
            IsNegotiable = request.IsNegotiable,
            MinAcceptablePrice = request.MinAcceptablePrice,
            Condition = request.Condition,
            Size = request.Size,
            Color = request.Color,
            Measurements = request.Measurements,
            Defects = request.Defects,
            City = request.City,
            CategoryId = request.CategoryId,
            BrandId = request.BrandId,
            Status = ProductStatus.Draft
        };

        await productRepository.CreateAsync(product, ct);
        return Result.Success(product.Id);
    }

    public async Task<Result> UpdateProductAsync(Guid productId, Guid sellerId, UpdateProductRequest request, CancellationToken ct = default)
    {
        var product = await productRepository.GetByIdAsync(productId, ct);
        if (product is null)
            return Result.Failure(Error.NotFound("Product not found."));

        if (product.SellerId != sellerId)
            return Result.Failure(Error.Forbidden("You do not own this product."));

        if (request.Title is not null) product.Title = request.Title;
        if (request.Description is not null) product.Description = request.Description;
        if (request.Price is not null) product.Price = request.Price.Value;
        if (request.IsNegotiable is not null) product.IsNegotiable = request.IsNegotiable.Value;
        if (request.MinAcceptablePrice is not null) product.MinAcceptablePrice = request.MinAcceptablePrice;
        if (request.Condition is not null) product.Condition = request.Condition.Value;
        if (request.Size is not null) product.Size = request.Size;
        if (request.Color is not null) product.Color = request.Color;
        if (request.Measurements is not null) product.Measurements = request.Measurements;
        if (request.Defects is not null) product.Defects = request.Defects;
        if (request.City is not null) product.City = request.City;

        await productRepository.UpdateAsync(product, ct);
        return Result.Success();
    }

    public async Task<Result> DeleteProductAsync(Guid productId, Guid sellerId, CancellationToken ct = default)
    {
        var product = await productRepository.GetByIdAsync(productId, ct);
        if (product is null)
            return Result.Failure(Error.NotFound("Product not found."));

        if (product.SellerId != sellerId)
            return Result.Failure(Error.Forbidden("You do not own this product."));

        await productRepository.DeleteAsync(product, ct);
        return Result.Success();
    }

    public async Task<Result> PublishProductAsync(Guid productId, Guid sellerId, CancellationToken ct = default)
    {
        var product = await productRepository.GetByIdWithImagesAsync(productId, ct);
        if (product is null)
            return Result.Failure(Error.NotFound("Product not found."));

        if (product.SellerId != sellerId)
            return Result.Failure(Error.Forbidden("You do not own this product."));

        if (!product.Images.Any())
            return Result.Failure(Error.Validation("At least one image is required to publish a listing."));

        product.Status = ProductStatus.Active;
        await productRepository.UpdateAsync(product, ct);
        return Result.Success();
    }

    public async Task<Result> PauseProductAsync(Guid productId, Guid sellerId, CancellationToken ct = default)
    {
        var product = await productRepository.GetByIdAsync(productId, ct);
        if (product is null)
            return Result.Failure(Error.NotFound("Product not found."));

        if (product.SellerId != sellerId)
            return Result.Failure(Error.Forbidden("You do not own this product."));

        product.Status = ProductStatus.Paused;
        await productRepository.UpdateAsync(product, ct);
        return Result.Success();
    }

    public async Task<Result> MarkAsSoldAsync(Guid productId, Guid sellerId, CancellationToken ct = default)
    {
        var product = await productRepository.GetByIdAsync(productId, ct);
        if (product is null)
            return Result.Failure(Error.NotFound("Product not found."));

        if (product.SellerId != sellerId)
            return Result.Failure(Error.Forbidden("You do not own this product."));

        product.Status = ProductStatus.Sold;
        await productRepository.UpdateAsync(product, ct);
        return Result.Success();
    }

    public async Task<Result<IReadOnlyList<ProductSummaryResponse>>> GetSellerProductsAsync(Guid sellerId, CancellationToken ct = default)
    {
        var products = await productRepository.GetBySellerIdAsync(sellerId, ct);
        var responses = products.Select(ToSummary).ToList();
        return Result.Success<IReadOnlyList<ProductSummaryResponse>>(responses);
    }

    public async Task<Result<ProductImageResponse>> UploadProductImageAsync(
        Guid productId, Guid sellerId, Stream imageStream, string fileName, string contentType, CancellationToken ct = default)
    {
        var product = await productRepository.GetByIdWithImagesAsync(productId, ct);
        if (product is null)
            return Result.Failure<ProductImageResponse>(Error.NotFound("Product not found."));

        if (product.SellerId != sellerId)
            return Result.Failure<ProductImageResponse>(Error.Forbidden("You do not own this product."));

        var ext = Path.GetExtension(fileName);
        var blobName = $"{sellerId}/products/{productId}/{Guid.NewGuid()}{ext}";
        var url = await blobStorageService.UploadAsync(imageStream, blobName, contentType, ct);

        var isCover = !product.Images.Any();
        var sortOrder = product.Images.Count;

        var image = new ProductImage
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            Url = url,
            IsCover = isCover,
            SortOrder = sortOrder
        };

        await productImageRepository.CreateAsync(image, ct);
        return Result.Success(new ProductImageResponse(image.Id, image.Url, image.IsCover, image.SortOrder));
    }

    public async Task<Result> DeleteProductImageAsync(Guid productId, Guid imageId, Guid sellerId, CancellationToken ct = default)
    {
        var product = await productRepository.GetByIdAsync(productId, ct);
        if (product is null)
            return Result.Failure(Error.NotFound("Product not found."));

        if (product.SellerId != sellerId)
            return Result.Failure(Error.Forbidden("You do not own this product."));

        var image = await productImageRepository.GetByIdAsync(imageId, ct);
        if (image is null || image.ProductId != productId)
            return Result.Failure(Error.NotFound("Image not found."));

        await blobStorageService.DeleteAsync(image.Url, ct);
        await productImageRepository.DeleteAsync(image, ct);

        // If deleted image was the cover, promote the next image
        if (image.IsCover)
        {
            var remaining = await productImageRepository.GetByProductIdAsync(productId, ct);
            if (remaining.Count > 0)
                await productImageRepository.SetCoverAsync(productId, remaining[0].Id, ct);
        }

        return Result.Success();
    }

    public async Task<Result<IReadOnlyList<ProductImageResponse>>> GetProductImagesAsync(Guid productId, Guid sellerId, CancellationToken ct = default)
    {
        var product = await productRepository.GetByIdAsync(productId, ct);
        if (product is null)
            return Result.Failure<IReadOnlyList<ProductImageResponse>>(Error.NotFound("Product not found."));

        if (product.SellerId != sellerId)
            return Result.Failure<IReadOnlyList<ProductImageResponse>>(Error.Forbidden("You do not own this product."));

        var images = await productImageRepository.GetByProductIdAsync(productId, ct);
        var result = images.Select(i => new ProductImageResponse(i.Id, i.Url, i.IsCover, i.SortOrder))
                           .ToList();

        return Result.Success<IReadOnlyList<ProductImageResponse>>(result);
    }

    private static ProductSummaryResponse ToSummary(Product p)
    {
        var sorted = p.Images.OrderBy(i => !i.IsCover).ThenBy(i => i.SortOrder).ToList();
        return new(
            p.Id, p.Title, p.Price, p.IsNegotiable, p.Condition, p.Status,
            sorted.FirstOrDefault()?.Url,
            sorted.Select(i => i.Url).ToList(),
            p.City, p.Category?.Name, p.Brand?.Name,
            p.Seller?.DisplayName ?? "Unknown", p.SellerId,
            p.ViewCount, p.WishlistCount, p.CreatedAt);
    }

    private static ProductDetailResponse ToDetail(Product p) => new(
        p.Id, p.Title, p.Description, p.Price, p.OriginalPrice, p.IsNegotiable,
        p.Condition, p.Status, p.Size, p.Color, p.Measurements, p.Defects, p.City,
        p.CategoryId, p.Category?.Name, p.BrandId, p.Brand?.Name,
        p.SellerId, p.Seller?.DisplayName ?? "Unknown", p.Seller?.Username,
        p.Seller?.ImageUrl, p.Seller?.IsVerifiedSeller ?? false,
        p.Images.OrderBy(i => i.SortOrder).Select(i => i.Url).ToList(),
        p.ViewCount, p.WishlistCount, p.CreatedAt);
}
