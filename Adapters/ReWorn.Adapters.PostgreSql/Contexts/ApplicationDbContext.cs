using System.Linq.Expressions;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using ReWorn.Common.EF.Persistence;

namespace ReWorn.Adapters.PostgreSql.Contexts;

public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options,
    ISessionInfoProvider sessionInfoProvider)
    : IdentityDbContext<IdentityUser>(options)
{
    private UserInfo? CurrentUser => sessionInfoProvider.GetCurrentUser();

    public new DbSet<UserProfile> Users => Set<UserProfile>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();
    public DbSet<Offer> Offers => Set<Offer>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Report> Reports => Set<Report>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            var clrType = entityType.ClrType;

            if (typeof(IDeletionAuditedEntity).IsAssignableFrom(clrType))
            {
                var parameter = Expression.Parameter(clrType, "e");
                var deletedAtProp = Expression.Property(parameter, nameof(IDeletionAuditedEntity.DeletedAt));
                var notDeleted = Expression.Equal(deletedAtProp, Expression.Constant(null, typeof(DateTime?)));
                var lambda = Expression.Lambda(notDeleted, parameter);
                builder.Entity(clrType).HasQueryFilter(lambda);
            }
            else if (typeof(ISoftDeleted).IsAssignableFrom(clrType))
            {
                var parameter = Expression.Parameter(clrType, "e");
                var deletedProp = Expression.Property(parameter, nameof(ISoftDeleted.Deleted));
                var notDeleted = Expression.Equal(deletedProp, Expression.Constant(false));
                var lambda = Expression.Lambda(notDeleted, parameter);
                builder.Entity(clrType).HasQueryFilter(lambda);
            }

            if (typeof(IModificationAuditedEntity).IsAssignableFrom(clrType))
            {
                builder.Entity(clrType)
                    .Property(nameof(IModificationAuditedEntity.ModifiedAt))
                    .IsConcurrencyToken();

                if (typeof(IDeletionAuditedEntity).IsAssignableFrom(clrType))
                {
                    builder.Entity(clrType)
                        .Property(nameof(IDeletionAuditedEntity.DeletedAt))
                        .IsConcurrencyToken();
                }
            }
        }

        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    public override int SaveChanges()
    {
        UpdateAuditFields();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateAuditFields();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void UpdateAuditFields()
    {
        if (CurrentUser is null) return;

        foreach (var entry in ChangeTracker.Entries())
        {
            var entity = entry.Entity;

            if (entry.State == EntityState.Added)
            {
                if (entity is ICreationAuditedEntity creation)
                    creation.CreatedAt = DateTime.UtcNow;

                if (entity is IModificationAuditedEntity modOnCreate)
                    modOnCreate.ModifiedAt = DateTime.UtcNow;
            }
            else if (entry.State == EntityState.Modified && entity is IModificationAuditedEntity modification)
            {
                modification.ModifiedAt = DateTime.UtcNow;
            }
            else if (entry.State == EntityState.Deleted)
            {
                if (entity is IDeletionAuditedEntity deletion)
                {
                    entry.State = EntityState.Modified;
                    deletion.DeletedAt = DateTime.UtcNow;
                    if (entity is ISoftDeleted soft) soft.Deleted = true;
                }
                else if (entity is ISoftDeleted softOnly)
                {
                    entry.State = EntityState.Modified;
                    softOnly.Deleted = true;
                }
            }
        }
    }
}
