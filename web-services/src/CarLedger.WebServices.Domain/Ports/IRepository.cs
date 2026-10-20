using CarLedger.WebServices.Domain.Entities.Common;

namespace CarLedger.WebServices.Domain.Ports;

/// <summary>
/// Writable repository for a domain entity. Persist with <see cref="IUnitOfWork"/>.
/// </summary>
/// <typeparam name="TEntity">Concrete entity type.</typeparam>
public interface IRepository<TEntity> : IReadOnlyRepository<TEntity>
    where TEntity : Entity
{
    /// <summary>Tracks a new entity for insert.</summary>
    void Add(TEntity entity);

    /// <summary>Marks an entity as modified.</summary>
    void Update(TEntity entity);

    /// <summary>Removes or soft-deletes an entity according to persistence rules.</summary>
    void Remove(TEntity entity);
}
