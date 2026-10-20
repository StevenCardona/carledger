using System.Linq.Expressions;
using CarLedger.WebServices.Domain.Entities.Common;

namespace CarLedger.WebServices.Domain.Ports;

/// <summary>
/// Read-only access to a domain entity. Does not mutate state.
/// </summary>
/// <typeparam name="TEntity">Concrete entity type.</typeparam>
public interface IReadOnlyRepository<TEntity>
    where TEntity : Entity
{
    /// <summary>Loads an entity by primary key, or null if missing / soft-deleted.</summary>
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Lists entities matching an optional predicate.</summary>
    Task<IReadOnlyList<TEntity>> ListAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        CancellationToken cancellationToken = default);

    /// <summary>Returns whether any entity matches the predicate.</summary>
    Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);
}
