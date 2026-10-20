using CarLedger.WebServices.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CarLedger.WebServices.Persistence.Seed;

/// <summary>
/// Idempotent Development seed for Colombian-market vehicle makes and models.
/// Upserts by <c>code</c>; does not delete unrelated rows or demo trims.
/// </summary>
public sealed class ColombiaVehicleCatalogSeeder(
    CoreDbContext db,
    ILogger<ColombiaVehicleCatalogSeeder> logger)
{
    /// <summary>
    /// Ensures curated makes and five models each exist. Safe on every Development startup.
    /// </summary>
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var utcNow = DateTimeOffset.UtcNow;
        var makesAdded = 0;
        var modelsAdded = 0;

        var existingMakes = await db.VehicleMakes
            .IgnoreQueryFilters()
            .ToListAsync(cancellationToken);
        var makesByCode = existingMakes.ToDictionary(
            item => item.Code,
            StringComparer.OrdinalIgnoreCase);

        var existingModels = await db.VehicleModels
            .IgnoreQueryFilters()
            .ToListAsync(cancellationToken);
        var modelsByMakeAndCode = existingModels.ToDictionary(
            item => (item.MakeId, Code: item.Code.ToLowerInvariant()));

        foreach (var makeRow in ColombiaVehicleCatalogData.Makes)
        {
            if (!makesByCode.TryGetValue(makeRow.Code, out var make))
            {
                make = new VehicleMake
                {
                    Id = Guid.NewGuid(),
                    Code = makeRow.Code,
                    Name = makeRow.Name,
                    CreatedAt = utcNow,
                    UpdatedAt = utcNow
                };
                db.VehicleMakes.Add(make);
                makesByCode[makeRow.Code] = make;
                makesAdded++;
            }
            else if (!string.Equals(make.Name, makeRow.Name, StringComparison.Ordinal))
            {
                make.Name = makeRow.Name;
                make.UpdatedAt = utcNow;
            }

            foreach (var modelRow in makeRow.Models)
            {
                var key = (make.Id, Code: modelRow.Code.ToLowerInvariant());
                if (modelsByMakeAndCode.ContainsKey(key))
                {
                    var existing = modelsByMakeAndCode[key];
                    if (!string.Equals(existing.Name, modelRow.Name, StringComparison.Ordinal))
                    {
                        existing.Name = modelRow.Name;
                        existing.UpdatedAt = utcNow;
                    }

                    continue;
                }

                var model = new VehicleModel
                {
                    Id = Guid.NewGuid(),
                    MakeId = make.Id,
                    Code = modelRow.Code,
                    Name = modelRow.Name,
                    CreatedAt = utcNow,
                    UpdatedAt = utcNow
                };
                db.VehicleModels.Add(model);
                modelsByMakeAndCode[key] = model;
                modelsAdded++;
            }
        }

        if (makesAdded > 0 || modelsAdded > 0 || db.ChangeTracker.HasChanges())
        {
            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation(
                "Colombia vehicle catalog ensured ({MakeCount} makes in seed, +{MakesAdded} makes, +{ModelsAdded} models).",
                ColombiaVehicleCatalogData.Makes.Length,
                makesAdded,
                modelsAdded);
            return;
        }

        logger.LogInformation(
            "Colombia vehicle catalog already present ({MakeCount} makes).",
            ColombiaVehicleCatalogData.Makes.Length);
    }
}
