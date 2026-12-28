using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ReWorn.Common.Models;
using ReWorn.Common.Models.Traits;
using ReWorn.Common.Traits;

namespace ReWorn.Common.EF.Persistence;

public abstract class BaseFilterableDbContext(
    DbContextOptions options,
    ISessionInfoProvider sessionInfoProvider)
    : DbContext(options)
{
    private UserInfo? CurrentUser => sessionInfoProvider.GetCurrentUser();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var clrType = entityType.ClrType;

            if (typeof(IDeletionAuditedEntity).IsAssignableFrom(clrType))
            {
                var parameter = Expression.Parameter(clrType, "e");
                var deletedAtProp = Expression.Property(parameter, nameof(IDeletionAuditedEntity.DeletedAt));
                var notDeleted = Expression.Equal(deletedAtProp, Expression.Constant(null, typeof(DateTime?)));
                var lambda = Expression.Lambda(notDeleted, parameter);
                modelBuilder.Entity(clrType).HasQueryFilter(lambda);
            }
            else if (typeof(ISoftDeleted).IsAssignableFrom(clrType))
            {
                var parameter = Expression.Parameter(clrType, "e");
                var deletedProp = Expression.Property(parameter, nameof(ISoftDeleted.Deleted));
                var notDeleted = Expression.Equal(deletedProp, Expression.Constant(false));
                var lambda = Expression.Lambda(notDeleted, parameter);
                modelBuilder.Entity(clrType).HasQueryFilter(lambda);
            }

            if (typeof(IModificationAuditedEntity).IsAssignableFrom(clrType))
            {
                modelBuilder.Entity(clrType)
                    .Property(nameof(IModificationAuditedEntity.ModifiedAt))
                    .IsConcurrencyToken();

                if (typeof(IDeletionAuditedEntity).IsAssignableFrom(clrType))
                {
                    modelBuilder.Entity(clrType)
                        .Property(nameof(IDeletionAuditedEntity.DeletedAt))
                        .IsConcurrencyToken();
                }
            }
        }

        base.OnModelCreating(modelBuilder);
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
                {
                    creation.CreatedAt = DateTime.UtcNow;
                }
                if (entity is IModificationAuditedEntity modOnCreate)
                {
                    modOnCreate.ModifiedAt = DateTime.UtcNow;
                }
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
