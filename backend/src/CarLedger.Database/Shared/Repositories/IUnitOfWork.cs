namespace CarLedger.Database.Shared.Repositories;

/// <summary>
/// Commits every change of a use case at once: one call per use case.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
