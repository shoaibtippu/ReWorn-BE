namespace ReWorn.Application.Services;

public class OfferService(
    IOfferRepository offerRepository,
    IProductRepository productRepository,
    INotificationService notificationService) : IOfferService
{
    public async Task<Result<Guid>> MakeOfferAsync(Guid buyerId, MakeOfferRequest request, CancellationToken ct = default)
    {
        var product = await productRepository.GetByIdAsync(request.ProductId, ct);
        if (product is null)
            return Result.Failure<Guid>(Error.NotFound("Product not found."));

        if (product.SellerId == buyerId)
            return Result.Failure<Guid>(Error.Validation("You cannot make an offer on your own listing."));

        if (product.Status != ProductStatus.Active)
            return Result.Failure<Guid>(Error.Validation("This listing is no longer available."));

        if (!product.IsNegotiable)
            return Result.Failure<Guid>(Error.Validation("This listing does not accept offers."));

        var offer = new Offer
        {
            Id = Guid.NewGuid(),
            BuyerId = buyerId,
            ProductId = request.ProductId,
            Amount = request.Amount,
            Message = request.Message,
            Status = OfferStatus.Pending,
            ExpiresAt = DateTime.UtcNow.AddDays(3)
        };

        await offerRepository.CreateAsync(offer, ct);

        await notificationService.CreateNotificationAsync(
            product.SellerId,
            "New Offer Received",
            $"You received an offer of PKR {request.Amount:N0} on \"{product.Title}\".",
            $"/products/{product.Id}",
            ct);

        return Result.Success(offer.Id);
    }

    public async Task<Result> AcceptOfferAsync(Guid offerId, Guid sellerId, CancellationToken ct = default)
    {
        var offer = await offerRepository.GetByIdAsync(offerId, ct);
        if (offer is null)
            return Result.Failure(Error.NotFound("Offer not found."));

        if (offer.Product.SellerId != sellerId)
            return Result.Failure(Error.Forbidden("You do not own this product."));

        if (offer.Status != OfferStatus.Pending && offer.Status != OfferStatus.Countered)
            return Result.Failure(Error.Validation("This offer cannot be accepted."));

        offer.Status = OfferStatus.Accepted;
        await offerRepository.UpdateAsync(offer, ct);

        await notificationService.CreateNotificationAsync(
            offer.BuyerId,
            "Offer Accepted!",
            $"Your offer on \"{offer.Product.Title}\" was accepted.",
            $"/products/{offer.ProductId}",
            ct);

        return Result.Success();
    }

    public async Task<Result> RejectOfferAsync(Guid offerId, Guid sellerId, CancellationToken ct = default)
    {
        var offer = await offerRepository.GetByIdAsync(offerId, ct);
        if (offer is null)
            return Result.Failure(Error.NotFound("Offer not found."));

        if (offer.Product.SellerId != sellerId)
            return Result.Failure(Error.Forbidden("You do not own this product."));

        if (offer.Status != OfferStatus.Pending && offer.Status != OfferStatus.Countered)
            return Result.Failure(Error.Validation("This offer cannot be rejected."));

        offer.Status = OfferStatus.Rejected;
        await offerRepository.UpdateAsync(offer, ct);

        await notificationService.CreateNotificationAsync(
            offer.BuyerId,
            "Offer Rejected",
            $"Your offer on \"{offer.Product.Title}\" was rejected.",
            $"/products/{offer.ProductId}",
            ct);

        return Result.Success();
    }

    public async Task<Result<Guid>> CounterOfferAsync(Guid offerId, Guid sellerId, CounterOfferRequest request, CancellationToken ct = default)
    {
        var original = await offerRepository.GetByIdAsync(offerId, ct);
        if (original is null)
            return Result.Failure<Guid>(Error.NotFound("Offer not found."));

        if (original.Product.SellerId != sellerId)
            return Result.Failure<Guid>(Error.Forbidden("You do not own this product."));

        if (original.Status != OfferStatus.Pending)
            return Result.Failure<Guid>(Error.Validation("This offer cannot be countered."));

        original.Status = OfferStatus.Countered;
        await offerRepository.UpdateAsync(original, ct);

        var counter = new Offer
        {
            Id = Guid.NewGuid(),
            BuyerId = original.BuyerId,
            ProductId = original.ProductId,
            Amount = request.Amount,
            Message = request.Message,
            Status = OfferStatus.Pending,
            ParentOfferId = original.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(3)
        };

        await offerRepository.CreateAsync(counter, ct);

        await notificationService.CreateNotificationAsync(
            original.BuyerId,
            "Counter Offer Received",
            $"The seller countered with PKR {request.Amount:N0} on \"{original.Product.Title}\".",
            $"/products/{original.ProductId}",
            ct);

        return Result.Success(counter.Id);
    }

    public async Task<Result> UpdateOfferAsync(Guid offerId, Guid buyerId, decimal newAmount, string? newMessage, CancellationToken ct = default)
    {
        var offer = await offerRepository.GetByIdAsync(offerId, ct);
        if (offer is null)
            return Result.Failure(Error.NotFound("Offer not found."));

        if (offer.BuyerId != buyerId)
            return Result.Failure(Error.Forbidden("This is not your offer."));

        if (offer.Status != OfferStatus.Pending)
            return Result.Failure(Error.Validation("Only pending offers can be edited."));

        offer.Amount = newAmount;
        offer.Message = newMessage;
        await offerRepository.UpdateAsync(offer, ct);
        return Result.Success();
    }

    public async Task<Result> WithdrawOfferAsync(Guid offerId, Guid buyerId, CancellationToken ct = default)
    {
        var offer = await offerRepository.GetByIdAsync(offerId, ct);
        if (offer is null)
            return Result.Failure(Error.NotFound("Offer not found."));

        if (offer.BuyerId != buyerId)
            return Result.Failure(Error.Forbidden("This is not your offer."));

        if (offer.Status != OfferStatus.Pending)
            return Result.Failure(Error.Validation("This offer cannot be withdrawn."));

        offer.Status = OfferStatus.Withdrawn;
        await offerRepository.UpdateAsync(offer, ct);

        return Result.Success();
    }

    public async Task<Result<IReadOnlyList<OfferResponse>>> GetOffersForProductAsync(Guid productId, Guid sellerId, CancellationToken ct = default)
    {
        var product = await productRepository.GetByIdAsync(productId, ct);
        if (product is null)
            return Result.Failure<IReadOnlyList<OfferResponse>>(Error.NotFound("Product not found."));

        if (product.SellerId != sellerId)
            return Result.Failure<IReadOnlyList<OfferResponse>>(Error.Forbidden("You do not own this product."));

        var offers = await offerRepository.GetByProductIdAsync(productId, ct);
        return Result.Success<IReadOnlyList<OfferResponse>>(offers.Select(ToResponse).ToList());
    }

    public async Task<Result<IReadOnlyList<OfferResponse>>> GetBuyerOffersAsync(Guid buyerId, CancellationToken ct = default)
    {
        var offers = await offerRepository.GetByBuyerIdAsync(buyerId, ct);
        return Result.Success<IReadOnlyList<OfferResponse>>(offers.Select(ToResponse).ToList());
    }

    public async Task<Result<IReadOnlyList<OfferResponse>>> GetSellerOffersAsync(Guid sellerId, CancellationToken ct = default)
    {
        var offers = await offerRepository.GetBySellerIdAsync(sellerId, ct);
        return Result.Success<IReadOnlyList<OfferResponse>>(offers.Select(ToResponse).ToList());
    }

    private static OfferResponse ToResponse(Offer o) => new(
        o.Id, o.ProductId, o.Product?.Title ?? "", o.BuyerId,
        o.Buyer?.DisplayName ?? "", o.Amount, o.Status, o.Message,
        o.ExpiresAt, o.ParentOfferId, o.CreatedAt);
}
