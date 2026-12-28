using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReWorn.Application.Models;

namespace ReWorn.Adapters.PostgreSql.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("Reviews");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Comment).HasMaxLength(1000);

        builder.HasIndex(r => new { r.ReviewerId, r.OrderId }).IsUnique();

        builder.HasOne(r => r.Reviewer)
            .WithMany()
            .HasForeignKey(r => r.ReviewerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Seller)
            .WithMany(u => u.ReceivedReviews)
            .HasForeignKey(r => r.SellerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
