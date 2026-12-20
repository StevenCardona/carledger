namespace CarLedger.Database.Seeding;

/// <summary>
/// Loads every catalog the app needs to run: places, vehicle makes and lines, expense concepts and maintenance
/// types. Called at startup and safe to run again.
/// </summary>
public class DatabaseSeeder(AppDbContext context)
{
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        await new DivipolaSeeder().SeedAsync(context, cancellationToken);
        await new VehicleCatalogSeeder().SeedAsync(context, cancellationToken);
        await new ExpenseCatalogSeeder().SeedAsync(context, cancellationToken);
        await new MaintenanceTypeSeeder().SeedAsync(context, cancellationToken);
    }
}
