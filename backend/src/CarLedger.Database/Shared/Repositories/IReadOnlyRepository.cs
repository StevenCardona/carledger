using System.Linq.Expressions;
using CarLedger.Models.Shared;

namespace CarLedger.Database.Shared.Repositories;

/// <summary>
/// Read access to one entity type. Soft-deleted rows are never returned.
/// </summary>
public interface IReadOnlyRepository<TEntity>
    where TEntity : Entity
{
    /// <summary>
    /// Loads one entity tracked by the context, so a use case can change it and save. Null when missing.
    /// </summary>
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken);

    /// <summary>
    /// Untracked query to compose in the use case: filter, sort, project and page, then materialize.
    /// EF translates all of it to SQL; never bring a table into memory to filter it there.
    /// </summary>
    IQueryable<TEntity> Query();

    /// <summary>
    /// Like <see cref="Query"/>, soft-deleted rows included. Only for the jobs that clean up deleted data.
    /// </summary>
    IQueryable<TEntity> QueryIncludingDeleted();
}
