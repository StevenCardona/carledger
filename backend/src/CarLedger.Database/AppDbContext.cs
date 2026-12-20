using System.Linq.Expressions;
using CarLedger.Database.Shared.Security;
using CarLedger.Models.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;

namespace CarLedger.Database;

/// <summary>
/// The single EF Core context. Each entity is configured in <c>&lt;Context&gt;/&lt;Entity&gt;Configuration.cs</c>.
/// Enums are stored as text, money as <c>numeric(14,2)</c>, foreign keys never cascade, sensitive columns are
/// encrypted, and every <see cref="AuditableEntity"/> hides its soft-deleted rows and gets its audit timestamps on save.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options, DataProtector protector) : DbContext(options)
{
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SetAuditTimestamps();

        int changedRows = await base.SaveChangesAsync(cancellationToken);

        return changedRows;
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<Enum>().HaveConversion<string>();
        configurationBuilder.Properties<decimal>().HavePrecision(14, 2);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        EncryptedStringConverter encryptedConverter = new(protector);

        foreach (IMutableEntityType entityType in modelBuilder.Model.GetEntityTypes())
        {
            bool isEntity = typeof(Entity).IsAssignableFrom(entityType.ClrType);
            if (isEntity)
            {
                entityType.FindProperty(nameof(Entity.Id))!.ValueGenerated = ValueGenerated.Never;
            }

            bool isAuditable = typeof(AuditableEntity).IsAssignableFrom(entityType.ClrType);
            if (isAuditable)
            {
                HideSoftDeletedRows(modelBuilder, entityType.ClrType);
            }

            foreach (IMutableForeignKey foreignKey in entityType.GetForeignKeys())
            {
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }

            foreach (IMutableProperty property in entityType.GetProperties())
            {
                bool isEncrypted = property.FindAnnotation(EncryptedPropertyExtensions.AnnotationName) is not null;
                if (isEncrypted)
                {
                    property.SetValueConverter(encryptedConverter);
                }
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

        foreach (EntityEntry<AppendOnlyEntity> entry in ChangeTracker.Entries<AppendOnlyEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
            }
        }
    }
}
