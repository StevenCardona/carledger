using CarLedger.Application.Maintenance.Rules;
using CarLedger.Application.Movements;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Application.Vehicles;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Maintenance;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Maintenance.UseCases.UpdateMaintenancePlanItem;

/// <summary>
/// Changes one item of the plan (adds it if the type was not in the plan) and returns the whole plan.
/// </summary>
public class UpdateMaintenancePlanItemUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IReadOnlyRepository<MaintenanceType> maintenanceTypes,
    IRepository<MaintenancePlanItem> planItems,
    IReadOnlyRepository<OdometerReading> odometerReadings,
    IUnitOfWork unitOfWork,
    MaintenancePlanReader planReader)
{
    public async Task<Result<MaintenancePlanOutput>> ExecuteAsync(
        Guid actorId,
        Guid vehicleId,
        Guid maintenanceTypeId,
        UpdateMaintenancePlanItemInput input,
        CancellationToken cancellationToken)
    {
        Vehicle? vehicle = await vehicles.Query()
            .FirstOrDefaultAsync(candidate => candidate.Id == vehicleId && candidate.UserId == actorId, cancellationToken);
        if (vehicle is null)
        {
            return Fail(VehicleErrors.NotFound());
        }

        bool typeExists = await maintenanceTypes.AnyAsync(type => type.Id == maintenanceTypeId, cancellationToken);
        if (!typeExists)
        {
            return Fail(MaintenanceErrors.TypeNotFound());
        }

        bool isActive = input.IsActive ?? true;
        bool hasInterval = input.IntervalKm is not null || input.IntervalMonths is not null;
        if (isActive && !hasInterval)
        {
            return Fail(MaintenanceErrors.IntervalRequired());
        }

        bool isValidKm = input.IntervalKm is null or >= MaintenanceLimits.MinIntervalKm and <= MaintenanceLimits.MaxIntervalKm;
        bool isValidMonths = input.IntervalMonths is null or >= MaintenanceLimits.MinIntervalMonths and <= MaintenanceLimits.MaxIntervalMonths;
        if (!isValidKm || !isValidMonths)
        {
            return Fail(MaintenanceErrors.InvalidInterval());
        }

        int? currentKm = await OdometerQueries.LastKmAsync(odometerReadings, vehicleId, cancellationToken);
        int maxLastKm = currentKm ?? MovementOdometer.MaxKm;
        bool isValidLastDate = input.LastDoneDate is null || input.LastDoneDate <= BogotaClock.Today();
        bool isValidLastKm = input.LastDoneKm is null || (input.LastDoneKm >= 0 && input.LastDoneKm <= maxLastKm);
        if (!isValidLastDate || !isValidLastKm)
        {
            return Fail(MaintenanceErrors.InvalidLastDone());
        }

        Guid? storedId = await planItems.Query()
            .Where(item => item.VehicleId == vehicleId && item.MaintenanceTypeId == maintenanceTypeId)
            .Select(item => (Guid?)item.Id)
            .FirstOrDefaultAsync(cancellationToken);
        MaintenancePlanItem item;
        if (storedId is null)
        {
            item = new MaintenancePlanItem { VehicleId = vehicleId, MaintenanceTypeId = maintenanceTypeId };
            planItems.Add(item);
        }
        else
        {
            item = (await planItems.GetByIdAsync(storedId.Value, cancellationToken))!;
        }

        item.IntervalKm = input.IntervalKm;
        item.IntervalMonths = input.IntervalMonths;
        item.IsActive = isActive;
        item.LastDoneDate = input.LastDoneDate;
        item.LastDoneKm = input.LastDoneKm;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        MaintenancePlanOutput output = await planReader.ReadAsync(actorId, vehicle, cancellationToken);

        return Result<MaintenancePlanOutput>.Success(output);
    }

    private static Result<MaintenancePlanOutput> Fail(Error error)
    {
        return Result<MaintenancePlanOutput>.Failure(error);
    }
}
