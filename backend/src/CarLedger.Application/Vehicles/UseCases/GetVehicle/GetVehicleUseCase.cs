using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Vehicles.UseCases.GetVehicle;

public class GetVehicleUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IReadOnlyRepository<VehicleModality> vehicleModalities,
    IReadOnlyRepository<OdometerReading> odometerReadings)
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

        int? currentKm = await odometerReadings.Query()
            .Where(reading => reading.VehicleId == vehicleId)
            .MaxAsync(reading => (int?)reading.Km, cancellationToken);

        VehicleDetailOutput output = VehicleDetailMapper.From(vehicle, currentModality, currentKm);

        return Result<VehicleDetailOutput>.Success(output);
    }
}
