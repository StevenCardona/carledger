using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Catalog.UseCases.ListMaintenanceTypes;

/// <summary>
/// The maintenance types in catalog order, to choose what was done.
/// </summary>
public class ListMaintenanceTypesUseCase(IReadOnlyRepository<MaintenanceType> maintenanceTypes)
{
    public async Task<IReadOnlyList<MaintenanceTypeOutput>> ExecuteAsync(CancellationToken cancellationToken)
    {
        List<MaintenanceTypeOutput> output = await maintenanceTypes.Query()
            .OrderBy(type => type.SortOrder)
            .Select(type => new MaintenanceTypeOutput(type.Id, type.Code, type.Name, type.RequiresDescription))
            .ToListAsync(cancellationToken);

        return output;
    }
}
