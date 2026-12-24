using CarLedger.Models.People;
using CarLedger.Application.Legal;
using CarLedger.Application.Legal.Rules;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Application.Vehicles.Rules;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Vehicles.UseCases.GetVehicle;

public class GetVehicleUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IReadOnlyRepository<VehicleModality> vehicleModalities,
    IReadOnlyRepository<OdometerReading> odometerReadings,
    DepreciationRules depreciationRules,
    VehicleObligationsReader obligationsReader,
    IReadOnlyRepository<DriverAssignment> assignments)
{
    public async Task<Result<VehicleDetailOutput>> ExecuteAsync(Guid actorId, Guid vehicleId, CancellationToken cancellationToken)
    {
        Vehicle? vehicle = await vehicles.Query()
            .Include(candidate => candidate.RegistrationMunicipality)
            .Include(candidate => candidate.Photos)
            .Where(candidate => candidate.Id == vehicleId && candidate.UserId == actorId)
            .FirstOrDefaultAsync(cancellationToken);
        if (vehicle is null)
        {
            return Result<VehicleDetailOutput>.Failure(VehicleErrors.NotFound());
        }

        VehicleModality? currentModality = await vehicleModalities.Query()
            .Where(modality => modality.VehicleId == vehicleId && modality.ValidTo == null)
            .FirstOrDefaultAsync(cancellationToken);

        int? currentKm = await OdometerQueries.LastKmAsync(odometerReadings, vehicleId, cancellationToken);

        DateOnly today = BogotaClock.Today();
        decimal? estimatedValue = EstimateVehicleValue.Estimate(vehicle.PurchasePrice, vehicle.PurchaseDate, today, depreciationRules);

        VehicleObligations vehicleObligations = (await obligationsReader.ReadAsync(actorId, vehicleId, today, cancellationToken))!;
        List<LegalCostItem> costItems = vehicleObligations.Items
            .Select(item => new LegalCostItem(item.Rule, item.Record?.LastPaidOn, item.Record?.LastPaidAmount))
            .ToList();
        decimal? monthlyLegalCost = CalculateLegalMonthlyCost.Calculate(costItems, today);

        Dictionary<Guid, List<VehicleAssignedPersonOutput>> assignedPeople =
            await AssignmentLookup.CurrentByVehicleAsync(assignments, [vehicleId], cancellationToken);
        List<VehicleAssignedPersonOutput> vehiclePeople = assignedPeople.GetValueOrDefault(vehicleId) ?? [];

        VehicleDetailOutput output = VehicleDetailMapper.From(vehicle, currentModality, currentKm, estimatedValue, monthlyLegalCost, vehiclePeople);

        return Result<VehicleDetailOutput>.Success(output);
    }
}
