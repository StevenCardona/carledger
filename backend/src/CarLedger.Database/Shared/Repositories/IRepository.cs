using CarLedger.Models.Shared;

namespace CarLedger.Database.Shared.Repositories;

/// <summary>
/// Write access to one entity type. Nothing is written until <see cref="IUnitOfWork.SaveChangesAsync"/>.
/// </summary>
public interface IRepository<TEntity> : IReadOnlyRepository<TEntity>
    where TEntity : Entity
{
    void Add(TEntity entity);

    void Update(TEntity entity);

    /// <summary>
    /// Soft-deletes an <see cref="AuditableEntity"/>; any other entity is deleted for real.
    /// </summary>
    void Remove(TEntity entity);
}
