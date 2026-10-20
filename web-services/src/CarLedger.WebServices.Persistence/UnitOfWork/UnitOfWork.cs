using CarLedger.WebServices.Domain.Ports;

namespace CarLedger.WebServices.Persistence.UnitOfWork;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly CoreDbContext _dbContext;

    public UnitOfWork(CoreDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _dbContext.SaveChangesAsync(cancellationToken);
}
