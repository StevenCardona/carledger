using System.Linq.Expressions;
using CarLedger.Models.Shared;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Database.Shared.Repositories;

/// <summary>
/// The one generic implementation of both repository interfaces, over <see cref="AppDbContext"/>.
/// </summary>
public sealed class Repository<TEntity>(AppDbContext dbContext) : IRepository<TEntity>
    where TEntity : Entity
{
    private readonly DbSet<TEntity> entities = dbContext.Set<TEntity>();

    public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        TEntity? entity = await entities.FirstOrDefaultAsync(
            existingEntity => existingEntity.Id == id,
            cancellationToken);

        return entity;
    }

    public async Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken)
    {
        bool exists = await entities.AnyAsync(predicate, cancellationToken);

        return exists;
    }

    public IQueryable<TEntity> Query()
    {
        return entities.AsNoTracking();
    }

    public IQueryable<TEntity> QueryIncludingDeleted()
    {
        return entities.IgnoreQueryFilters().AsNoTracking();
    }

    public void Add(TEntity entity)
    {
        entities.Add(entity);
    }

    public void Update(TEntity entity)
    {
        entities.Update(entity);
    }

    public void Remove(TEntity entity)
    {
        if (entity is AuditableEntity auditableEntity)
        {
            // Soft delete: the audit timestamps are set when the unit of work saves.
            auditableEntity.DeletedAt = DateTimeOffset.UtcNow;
            entities.Update(entity);
            return;
        }

        entities.Remove(entity);
    }
}
