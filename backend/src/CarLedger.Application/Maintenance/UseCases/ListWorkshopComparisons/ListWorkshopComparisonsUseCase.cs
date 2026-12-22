using CarLedger.Application.Maintenance.Rules;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Maintenance;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Maintenance.UseCases.ListWorkshopComparisons;

/// <summary>
/// For each maintenance type of the vehicle done at two or more workshops, the comparison of the latest prices
/// (KB §8.3). Only records with a single type count: a total cannot be split per type.
/// </summary>
public class ListWorkshopComparisonsUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IReadOnlyRepository<MaintenanceRecord> records,
    MaintenanceRules maintenanceRules)
{
    public async Task<Result<IReadOnlyList<WorkshopComparisonOutput>>> ExecuteAsync(
        Guid actorId,
        Guid vehicleId,
        CancellationToken cancellationToken)
    {
        bool isOwnVehicle = await vehicles.AnyAsync(
            vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId,
            cancellationToken);
        if (!isOwnVehicle)
        {
            return Result<IReadOnlyList<WorkshopComparisonOutput>>.Failure(VehicleErrors.NotFound());
        }

        var singleTypeRecords = await records.Query()
            .Where(record => record.VehicleId == vehicleId && record.WorkshopId != null && record.Items.Count == 1)
            .Select(record => new
            {
                record.Items.First().MaintenanceTypeId,
                TypeCode = record.Items.First().MaintenanceType!.Code,
                TypeName = record.Items.First().MaintenanceType!.Name,
                TypeOrder = record.Items.First().MaintenanceType!.SortOrder,
                WorkshopId = record.WorkshopId!.Value,
                WorkshopName = record.Workshop!.Name,
                record.Date,
                record.CreatedAt,
                record.TotalCost
            })
            .ToListAsync(cancellationToken);

        List<WorkshopComparisonOutput> output = [];
        var byType = singleTypeRecords.GroupBy(record => new { record.MaintenanceTypeId, record.TypeCode, record.TypeName, record.TypeOrder });
        foreach (var sameType in byType.OrderBy(group => group.Key.TypeOrder))
        {
            List<WorkshopPrice> prices = sameType
                .Select(record => new WorkshopPrice(record.WorkshopId, record.WorkshopName, record.Date, record.CreatedAt, record.TotalCost))
                .ToList();
            WorkshopComparison? comparison = CompareWorkshops.For(prices, maintenanceRules.ComparisonMinDifference);
            if (comparison is null)
            {
                continue;
            }

            output.Add(new WorkshopComparisonOutput(
                sameType.Key.MaintenanceTypeId,
                sameType.Key.TypeCode,
                sameType.Key.TypeName,
                comparison.ExpensiveWorkshopId,
                comparison.ExpensiveWorkshopName,
                comparison.ExpensivePrice,
                comparison.CheapWorkshopId,
                comparison.CheapWorkshopName,
                comparison.CheapPrice,
                comparison.Difference));
        }

        return Result<IReadOnlyList<WorkshopComparisonOutput>>.Success(output);
    }
}
