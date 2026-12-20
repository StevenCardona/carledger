using System.Linq.Expressions;
using CarLedger.Models.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;

namespace CarLedger.Database;

/// <summary>
/// The single EF Core context. Domain entities are added from BC-03.
/// Every <see cref="AuditableEntity"/> hides its soft-deleted rows and gets its audit timestamps on save.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SetAuditTimestamps();

        int changedRows = await base.SaveChangesAsync(cancellationToken);

        return changedRows;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        foreach (IMutableEntityType entityType in modelBuilder.Model.GetEntityTypes())
        {
            bool isAuditable = typeof(AuditableEntity).IsAssignableFrom(entityType.ClrType);
            if (isAuditable)
            {
                HideSoftDeletedRows(modelBuilder, entityType.ClrType);
            }
        }
    }

    private static void HideSoftDeletedRows(ModelBuilder modelBuilder, Type entityClrType)
    {
        ParameterExpression entityParameter = Expression.Parameter(entityClrType, "entity");
        MemberExpression deletedAt = Expression.Property(entityParameter, nameof(AuditableEntity.DeletedAt));
        BinaryExpression isNotDeleted = Expression.Equal(deletedAt, Expression.Constant(null, typeof(DateTimeOffset?)));
        LambdaExpression filter = Expression.Lambda(isNotDeleted, entityParameter);

        modelBuilder.Entity(entityClrType).HasQueryFilter(filter);
    }

    private void SetAuditTimestamps()
    {
        DateTimeOffset now = DateTimeOffset.UtcNow;

        foreach (EntityEntry<AuditableEntity> entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }
    }
}
