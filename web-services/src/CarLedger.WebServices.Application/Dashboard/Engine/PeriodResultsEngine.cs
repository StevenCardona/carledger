using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Expenses;
using CarLedger.WebServices.Domain.Entities.Incomes;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;

namespace CarLedger.WebServices.Application.Dashboard.Engine;

public sealed class PeriodResultsEngine(
    IReadOnlyRepository<Vehicle> vehicleReadRepository,
    IReadOnlyRepository<VehicleClass> classReadRepository,
    IReadOnlyRepository<VehicleActivity> activityReadRepository,
    IReadOnlyRepository<Expense> expenseReadRepository,
    IReadOnlyRepository<Income> incomeReadRepository,
    IReadOnlyRepository<FuelLog> fuelLogReadRepository,
    IReadOnlyRepository<VehicleFieldChange> fieldChangeReadRepository,
    IReadOnlyRepository<ExpenseCategory> categoryReadRepository) : IPeriodResultsEngine
{
    public async Task<PeriodDataSet> LoadAsync(
        IReadOnlyCollection<Guid> vehicleIds,
        DateOnly upTo,
        CancellationToken cancellationToken = default)
    {
        var ids = vehicleIds.ToHashSet();
        if (ids.Count == 0)
        {
            return PeriodDataSet.Empty;
        }

        var vehicles = await vehicleReadRepository.ListAsync(
            vehicle => ids.Contains(vehicle.Id),
            cancellationToken);
        var classIds = vehicles.Select(vehicle => vehicle.VehicleClassId).ToHashSet();
        var classes = await classReadRepository.ListAsync(
            item => classIds.Contains(item.Id),
            cancellationToken);
        var activities = await activityReadRepository.ListAsync(
            activity => ids.Contains(activity.VehicleId) && activity.EndedOn == null,
            cancellationToken);
        var expenses = await expenseReadRepository.ListAsync(
            expense => ids.Contains(expense.VehicleId) && expense.EventDate <= upTo,
            cancellationToken);
        var incomes = await incomeReadRepository.ListAsync(
            income => ids.Contains(income.VehicleId) && income.EventDate <= upTo,
            cancellationToken);
        var fuelLogs = await fuelLogReadRepository.ListAsync(
            log => ids.Contains(log.VehicleId) && log.EventDate <= upTo,
            cancellationToken);
        var fieldChanges = await fieldChangeReadRepository.ListAsync(
            change => ids.Contains(change.VehicleId)
                && (change.FieldName == "odometer_km" || change.FieldName == "current_odometer"),
            cancellationToken);
        var categories = await categoryReadRepository.ListAsync(cancellationToken: cancellationToken);

        return new PeriodDataSet(
            vehicles,
            classes,
            activities,
            expenses,
            incomes,
            fuelLogs,
            fieldChanges,
            categories);
    }
}
