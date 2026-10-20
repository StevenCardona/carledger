using System.Linq.Expressions;
using CarLedger.WebServices.Domain.Entities.Common;
using CarLedger.WebServices.Domain.Ports;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.WebServices.Persistence.Repositories;

public sealed class Repository<TEntity> : IRepository<TEntity>, IReadOnlyRepository<TEntity>
    where TEntity : Entity
{
    private readonly CoreDbContext _dbContext;
    private readonly DbSet<TEntity> _dbSet;

    public Repository(CoreDbContext dbContext)
    {
        _dbContext = dbContext;
        _dbSet = dbContext.Set<TEntity>();
    }

    public Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _dbSet.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<TEntity>> ListAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> query = _dbSet.AsNoTracking();
        if (predicate is not null)
        {
            query = query.Where(predicate);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default) =>
        _dbSet.AnyAsync(predicate, cancellationToken);

    public void Add(TEntity entity) => _dbSet.Add(entity);

    public void Update(TEntity entity) => _dbSet.Update(entity);

    public void Remove(TEntity entity)
    {
        if (entity is AuditableEntity auditable)
        {
            auditable.DeletedAt = DateTimeOffset.UtcNow;
            auditable.UpdatedAt = DateTimeOffset.UtcNow;
            _dbSet.Update(entity);
            return;
        }

        _dbSet.Remove(entity);
    }
}
