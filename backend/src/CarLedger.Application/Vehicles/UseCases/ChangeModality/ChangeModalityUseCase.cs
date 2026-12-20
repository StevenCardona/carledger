using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Application.Vehicles.Rules;
using CarLedger.Application.Vehicles.UseCases.GetVehicle;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Vehicles.UseCases.ChangeModality;

/// <summary>
/// Changes what the vehicle does (KB §4.2): the current modality ends on the new date and the new one starts, so the
/// history keeps the previous one. The modality must fit the vehicle's type and service.
/// </summary>
public class ChangeModalityUseCase(
    VehicleRules rules,
    IReadOnlyRepository<Vehicle> vehicles,
    IRepository<VehicleModality> modalities,
    IUnitOfWork unitOfWork,
    GetVehicleUseCase getVehicle)
{
    public async Task<Result<VehicleDetailOutput>> ExecuteAsync(
        Guid actorId,
        Guid vehicleId,
        ChangeModalityInput input,
        CancellationToken cancellationToken)
    {
        Vehicle? vehicle = await vehicles.GetByIdAsync(vehicleId, cancellationToken);
        if (vehicle is null || vehicle.UserId != actorId)
        {
            return Fail(VehicleErrors.NotFound());
        }

        ModalityRule? rule = input.Modality is null ? null : rules.FindModality(input.Modality.Value);
        bool isAllowed = rule is not null && rule.Service == vehicle.Service && rule.Types.Contains(vehicle.Type);
        if (!isAllowed)
        {
            return Fail(Error.Validation(
                "vehicle.modality_not_allowed",
                "Elige a qué se dedica el vehículo. Tiene que ser una opción que corresponda a su tipo y servicio."));
        }

        DateOnly today = BogotaClock.Today();
        DateOnly validFrom = input.ValidFrom ?? today;
        if (validFrom > today)
        {
            return Fail(Error.Validation("vehicle.invalid_modality_date", "La fecha desde la que cambia no puede ser futura."));
        }

        List<VehicleModality> currentModalities = await modalities.Query()
            .Where(modality => modality.VehicleId == vehicleId && modality.ValidTo == null)
            .ToListAsync(cancellationToken);
        bool startsBeforeCurrent = currentModalities.Any(modality => validFrom < modality.ValidFrom);
        if (startsBeforeCurrent)
        {
            return Fail(Error.Validation(
                "vehicle.invalid_modality_date",
                "La fecha no puede ser anterior a la de la modalidad actual."));
        }

        foreach (VehicleModality previous in currentModalities)
        {
            previous.ValidTo = validFrom;
            modalities.Update(previous);
        }

        VehicleModality newModality = VehicleModalityBuilder.Build(vehicle, rule!, input.ModalityDetails, validFrom);
        modalities.Add(newModality);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        Result<VehicleDetailOutput> detail = await getVehicle.ExecuteAsync(actorId, vehicleId, cancellationToken);

        return detail;
    }

    private static Result<VehicleDetailOutput> Fail(Error error)
    {
        return Result<VehicleDetailOutput>.Failure(error);
    }
}
