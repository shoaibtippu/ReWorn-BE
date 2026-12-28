using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReWorn.Application.Models;

namespace ReWorn.Adapters.PostgreSql.Configurations;

public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.ToTable("UserProfiles");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.UserIdentityId).IsRequired();
        builder.Property(u => u.DisplayName).HasMaxLength(100);
        builder.Property(u => u.Username).HasMaxLength(50);
        builder.Property(u => u.Bio).HasMaxLength(500);
        builder.Property(u => u.ImageUrl).HasMaxLength(500);
        builder.Property(u => u.PhoneNumber).HasMaxLength(20);
        builder.Property(u => u.City).HasMaxLength(100);

        builder.HasIndex(u => u.UserIdentityId).IsUnique();
        builder.HasIndex(u => u.Username).IsUnique().HasFilter("\"Username\" IS NOT NULL");

        builder.HasOne(u => u.UserIdentity)
            .WithOne()
            .HasForeignKey<UserProfile>(u => u.UserIdentityId)
            .HasPrincipalKey<Microsoft.AspNetCore.Identity.IdentityUser>(i => i.Id)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
