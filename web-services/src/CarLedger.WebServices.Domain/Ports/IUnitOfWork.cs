namespace CarLedger.WebServices.Domain.Ports;

/// <summary>
/// Commits tracked changes for a use-case transaction boundary.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>Persists pending changes and returns the number of state entries written.</summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
