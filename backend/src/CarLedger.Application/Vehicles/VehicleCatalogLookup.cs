using CarLedger.Application.Shared.Text;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Vehicles;

/// <summary>
/// Finds the catalog make and line for the text on a registration card (ignoring accents and capitals).
/// </summary>
public class VehicleCatalogLookup(IReadOnlyRepository<VehicleMake> makes, IReadOnlyRepository<VehicleModel> models)
{
    public async Task<CatalogMatch> FindAsync(string brand, string line, CancellationToken cancellationToken)
    {
        string normalizedBrand = TextNormalizer.Normalize(brand);
        string normalizedLine = TextNormalizer.Normalize(line);

        Guid? makeId = await makes.Query()
            .Where(make => make.Name.ToUpper() == normalizedBrand)
            .Select(make => (Guid?)make.Id)
            .FirstOrDefaultAsync(cancellationToken);
        Guid? modelId = null;
        if (makeId is not null)
        {
            modelId = await models.Query()
                .Where(model => model.MakeId == makeId && model.Name.ToUpper() == normalizedLine)
                .Select(model => (Guid?)model.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }

        CatalogMatch match = new(makeId, modelId);

        return match;
    }
}
