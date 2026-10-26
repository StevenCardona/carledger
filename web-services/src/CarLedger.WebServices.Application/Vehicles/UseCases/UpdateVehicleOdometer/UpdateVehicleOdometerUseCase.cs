using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.UpdateVehicleOdometer;

/// <summary>Quick odometer update (design VD-05): no regression, audit row, cache invalidation.</summary>
public sealed class UpdateVehicleOdometerUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IRepository<Vehicle> vehicleRepository,
    IRepository<VehicleFieldChange> fieldChangeRepository,
    IUnitOfWork unitOfWork,
    IVehicleSummaryCache summaryCache,
    IValidator<UpdateVehicleOdometerInput> validator) : IUpdateVehicleOdometerUseCase
{
    private static readonly TimeSpan ColombiaOffset = TimeSpan.FromHours(-5);

    public async Task<Result<UpdateVehicleOdometerOutput>> ExecuteAsync(
        UpdateVehicleOdometerInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<UpdateVehicleOdometerOutput>.Failure(
                ResultStatus.ValidationError,
                validation.Errors.Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage)));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<UpdateVehicleOdometerOutput>.Failure(profile.Status, profile.Messages);
        }

        var ownership = await VehicleOwnershipAccess.FindActiveAsync(
            ownershipReadRepository,
            input.VehicleId,
            profile.Data!.Id,
            cancellationToken);
        var vehicle = ownership is null
            ? null
            : await vehicleRepository.GetByIdAsync(input.VehicleId, cancellationToken);
        if (vehicle is null)
        {
            return Result<UpdateVehicleOdometerOutput>.Failure(
                ResultStatus.NotFound,
                new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
        }

        var today = ColombiaCalendar.Today();
        var date = input.Date ?? today;
        if (date > today)
        {
            return Result<UpdateVehicleOdometerOutput>.Failure(
                ResultStatus.ValidationError,
                new Message("DATE_IN_FUTURE", "La fecha no puede ser futura."));
        }

        var previous = vehicle.CurrentOdometer;
        if (input.OdometerKm < previous)
        {
            return Result<UpdateVehicleOdometerOutput>.Failure(
                ResultStatus.UnprocessableEntity,
                new Message(
                    "ODOMETER_REGRESSION",
                    $"El kilometraje no puede ser menor a {previous:N0} km, el último que registraste."));
        }

        if (input.OdometerKm != previous)
        {
            fieldChangeRepository.Add(new VehicleFieldChange
            {
                Id = Guid.NewGuid(),
                VehicleId = vehicle.Id,
                UserId = profile.Data.Id,
                FieldName = "odometer_km",
                OldValue = previous.ToString(System.Globalization.CultureInfo.InvariantCulture),
                NewValue = input.OdometerKm.ToString(System.Globalization.CultureInfo.InvariantCulture),
                ChangedAt = input.Date is null
                    ? DateTimeOffset.UtcNow
                    : new DateTimeOffset(date.ToDateTime(new TimeOnly(12, 0)), ColombiaOffset)
            });

            vehicle.CurrentOdometer = input.OdometerKm;
            vehicleRepository.Update(vehicle);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await summaryCache.InvalidateAsync(vehicle.Id, profile.Data.Id, cancellationToken);

        return Result<UpdateVehicleOdometerOutput>.Success(new UpdateVehicleOdometerOutput
        {
            VehicleId = vehicle.Id,
            OdometerKm = vehicle.CurrentOdometer,
            PreviousOdometerKm = previous,
            Date = date
        });
    }
}
