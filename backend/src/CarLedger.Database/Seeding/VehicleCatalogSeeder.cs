using CarLedger.Models.Catalog;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Database.Seeding;

/// <summary>
/// Loads the makes and lines of the vehicle autocomplete. Safe to run again: it matches by code.
/// </summary>
internal class VehicleCatalogSeeder
{
    private sealed record ModelSeed(string Code, string Name, string Group);

    private sealed record MakeSeed(string Code, string Name, List<ModelSeed> Models);

    private sealed record VehicleCatalogSeed(List<MakeSeed> Makes);

    public async Task SeedAsync(AppDbContext context, CancellationToken cancellationToken)
    {
        VehicleCatalogSeed seed = await SeedDataReader.ReadAsync<VehicleCatalogSeed>("vehicle-catalog.json", cancellationToken);

        Dictionary<string, VehicleMake> makes = await context.Set<VehicleMake>()
            .Include(make => make.Models)
            .ToDictionaryAsync(make => make.Code, cancellationToken);

        foreach (MakeSeed makeSeed in seed.Makes)
        {
            bool makeExists = makes.TryGetValue(makeSeed.Code, out VehicleMake? make);
            if (!makeExists)
            {
                make = new VehicleMake { Code = makeSeed.Code };
                context.Add(make);
                makes[makeSeed.Code] = make;
            }

            make!.Name = makeSeed.Name;

            foreach (ModelSeed modelSeed in makeSeed.Models)
            {
                VehicleModel? model = make.Models.SingleOrDefault(existing => existing.Code == modelSeed.Code);
                if (model is null)
                {
                    model = new VehicleModel { Code = modelSeed.Code, Make = make };
                    make.Models.Add(model);
                }

                model.Name = modelSeed.Name;
                model.Group = Enum.Parse<VehicleGroup>(modelSeed.Group, ignoreCase: true);
            }
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
