using CarLedger.Models.Catalog;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Database.Seeding;

/// <summary>
/// Loads the maintenance types (KB §8.1). Safe to run again: it matches by code.
/// </summary>
internal class MaintenanceTypeSeeder
{
    private sealed record MaintenanceTypeSeed(string Code, string Name, bool RequiresDescription = false);

    private sealed record MaintenanceTypesSeed(List<MaintenanceTypeSeed> Types);

    public async Task SeedAsync(AppDbContext context, CancellationToken cancellationToken)
    {
        MaintenanceTypesSeed seed = await SeedDataReader.ReadAsync<MaintenanceTypesSeed>("maintenance-types.json", cancellationToken);

        Dictionary<string, MaintenanceType> types = await context.Set<MaintenanceType>()
            .ToDictionaryAsync(type => type.Code, cancellationToken);

        int order = 0;
        foreach (MaintenanceTypeSeed typeSeed in seed.Types)
        {
            order++;

            bool exists = types.TryGetValue(typeSeed.Code, out MaintenanceType? type);
            if (!exists)
            {
                type = new MaintenanceType { Code = typeSeed.Code };
                context.Add(type);
                types[typeSeed.Code] = type;
            }

            type!.Name = typeSeed.Name;
            type.SortOrder = order;
            type.RequiresDescription = typeSeed.RequiresDescription;
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
