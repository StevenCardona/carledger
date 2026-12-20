using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Application.Vehicles.UseCases.GetVehicle;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Vehicles.UseCases.UpdateVehicle;

/// <summary>
/// Edits purchase date, purchase price and appraisal. Card data is locked: it changes only with a new card (D-34).
/// </summary>
public class UpdateVehicleUseCase(
    IRepository<Vehicle> vehicles,
    IUnitOfWork unitOfWork,
    GetVehicleUseCase getVehicle)
{
    private const decimal MaxAmount = 99_999_999_999m;

    public async Task<Result<VehicleDetailOutput>> ExecuteAsync(Guid actorId, Guid vehicleId, UpdateVehicleInput input, CancellationToken cancellationToken)
    {
        Vehicle? vehicle = await vehicles.GetByIdAsync(vehicleId, cancellationToken);
        if (vehicle is null || vehicle.UserId != actorId)
        {
            return Result<VehicleDetailOutput>.Failure(VehicleErrors.NotFound());
        }

        bool hasOtherFields = input.OtherFields is { Count: > 0 };
        if (hasOtherFields)
        {
            Error locked = Error.Validation(
                "vehicle.card_field_locked",
                "Los datos de la tarjeta solo cambian con una tarjeta nueva. Aquí puedes editar la compra y el avalúo.");

            return Result<VehicleDetailOutput>.Failure(locked);
        }

        Error? invalid = Validate(input);
        if (invalid is not null)
        {
            return Result<VehicleDetailOutput>.Failure(invalid);
        }

        vehicle.PurchaseDate = input.PurchaseDate ?? vehicle.PurchaseDate;
        vehicle.PurchasePrice = input.PurchasePrice ?? vehicle.PurchasePrice;
        vehicle.TaxAppraisal = input.TaxAppraisal ?? vehicle.TaxAppraisal;

        vehicles.Update(vehicle);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        Result<VehicleDetailOutput> detail = await getVehicle.ExecuteAsync(actorId, vehicleId, cancellationToken);

        return detail;
    }

    private static Error? Validate(UpdateVehicleInput input)
    {
        bool isFutureDate = input.PurchaseDate is not null && input.PurchaseDate > BogotaClock.Today();
        if (isFutureDate)
        {
            return Error.Validation("vehicle.invalid_purchase_date", "La fecha de compra no puede ser futura.");
        }

        bool isInvalidPrice = input.PurchasePrice is < 0 or > MaxAmount;
        bool isInvalidAppraisal = input.TaxAppraisal is < 0 or > MaxAmount;
        if (isInvalidPrice || isInvalidAppraisal)
        {
            return Error.Validation("vehicle.invalid_amount", "Escribe un valor en pesos válido, sin negativos.");
        }

        return null;
    }
}
