namespace CarLedger.Database.Shared.Repositories;

public sealed class UnitOfWork(AppDbContext dbContext) : IUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        int changedRows = await dbContext.SaveChangesAsync(cancellationToken);

        return changedRows;
    }
}
