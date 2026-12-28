using ReWorn.Application.Enum;
using ReWorn.Common.Models;
using ReWorn.Common.Results;

namespace ReWorn.Application.Ports.In.Products;

public record CreateProductRequest(
    string Title,
    string? Description,
    decimal Price,
    decimal? OriginalPrice,
    bool IsNegotiable,
    decimal? MinAcceptablePrice,
    ProductCondition Condition,
    string? Size,
    string? Color,
    string? Measurements,
    string? Defects,
    string? City,
    Guid CategoryId,
    Guid? BrandId);

public record UpdateProductRequest(
    string? Title,
    string? Description,
    decimal? Price,
    bool? IsNegotiable,
    decimal? MinAcceptablePrice,
    ProductCondition? Condition,
    string? Size,
    string? Color,
    string? Measurements,
    string? Defects,
    string? City);

public record ProductSummaryResponse(
    Guid Id,
    string Title,
    decimal Price,
    bool IsNegotiable,
    ProductCondition Condition,
    ProductStatus Status,
    string? CoverImageUrl,
    List<string> ImageUrls,
    string? City,
    string? CategoryName,
    string? BrandName,
    string SellerDisplayName,
    Guid SellerId,
    int ViewCount,
    int WishlistCount,
    DateTime CreatedAt);

public record ProductDetailResponse(
    Guid Id,
    string Title,
    string? Description,
    decimal Price,
    decimal? OriginalPrice,
    bool IsNegotiable,
    ProductCondition Condition,
    ProductStatus Status,
    string? Size,
    string? Color,
    string? Measurements,
    string? Defects,
    string? City,
    Guid CategoryId,
    string? CategoryName,
    Guid? BrandId,
    string? BrandName,
    Guid SellerId,
    string SellerDisplayName,
    string? SellerUsername,
    string? SellerImageUrl,
    bool SellerIsVerified,
    List<string> ImageUrls,
    int ViewCount,
    int WishlistCount,
    DateTime CreatedAt);

public record ProductImageResponse(Guid Id, string Url, bool IsCover, int SortOrder);

public record ProductFilterRequest(
    string? Search,
    Guid? CategoryId,
    List<Guid>? BrandIds,
    ProductCondition? Condition,
    decimal? MinPrice,
    decimal? MaxPrice,
    string? City,
    bool? IsNegotiable,
    string? SortBy,
    bool SortAscending = false,
    int PageNumber = 1,
    int PageSize = 20,
    Guid? SellerId = null);

public interface IProductService
{
    Task<Result<PagedResult<ProductSummaryResponse>>> GetProductsAsync(ProductFilterRequest filter, CancellationToken ct = default);
    Task<Result<ProductDetailResponse>> GetProductByIdAsync(Guid id, CancellationToken ct = default);
    Task<Result<Guid>> CreateProductAsync(Guid sellerId, CreateProductRequest request, CancellationToken ct = default);
    Task<Result> UpdateProductAsync(Guid productId, Guid sellerId, UpdateProductRequest request, CancellationToken ct = default);
    Task<Result> DeleteProductAsync(Guid productId, Guid sellerId, CancellationToken ct = default);
    Task<Result> PublishProductAsync(Guid productId, Guid sellerId, CancellationToken ct = default);
    Task<Result> PauseProductAsync(Guid productId, Guid sellerId, CancellationToken ct = default);
    Task<Result> MarkAsSoldAsync(Guid productId, Guid sellerId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ProductSummaryResponse>>> GetSellerProductsAsync(Guid sellerId, CancellationToken ct = default);
    Task<Result<ProductImageResponse>> UploadProductImageAsync(Guid productId, Guid sellerId, Stream imageStream, string fileName, string contentType, CancellationToken ct = default);
    Task<Result> DeleteProductImageAsync(Guid productId, Guid imageId, Guid sellerId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ProductImageResponse>>> GetProductImagesAsync(Guid productId, Guid sellerId, CancellationToken ct = default);
}
