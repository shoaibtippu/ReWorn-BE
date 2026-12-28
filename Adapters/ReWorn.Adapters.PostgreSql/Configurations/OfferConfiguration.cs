using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReWorn.Application.Models;

namespace ReWorn.Adapters.PostgreSql.Configurations;

public class OfferConfiguration : IEntityTypeConfiguration<Offer>
{
    public void Configure(EntityTypeBuilder<Offer> builder)
    {
        builder.ToTable("Offers");
        builder.HasKey(o => o.Id);

        builder.Property(o => o.Amount).HasColumnType("numeric(12,2)");
        builder.Property(o => o.Status).HasConversion<string>();
        builder.Property(o => o.Message).HasMaxLength(500);

        builder.HasIndex(o => o.ProductId);
        builder.HasIndex(o => o.BuyerId);

        builder.HasOne(o => o.Buyer)
            .WithMany(u => u.SentOffers)
            .HasForeignKey(o => o.BuyerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.Product)
            .WithMany(p => p.Offers)
            .HasForeignKey(o => o.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(o => o.ParentOffer)
            .WithMany(o => o.CounterOffers)
            .HasForeignKey(o => o.ParentOfferId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
