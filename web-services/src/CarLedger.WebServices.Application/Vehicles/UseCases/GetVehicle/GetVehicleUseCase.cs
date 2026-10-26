using CarLedger.WebServices.Application.Vehicles.Models;
using CarLedger.WebServices.Application.Vehicles.Summary;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicle;

public sealed class GetVehicleUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IReadOnlyRepository<Vehicle> vehicleReadRepository,
    IReadOnlyRepository<VehicleActivity> activityReadRepository,
    IReadOnlyRepository<VehicleTrim> trimReadRepository,
    IReadOnlyRepository<VehicleModel> modelReadRepository,
    IReadOnlyRepository<VehicleMake> makeReadRepository,
    IReadOnlyRepository<Attachment> attachmentReadRepository,
    IObjectStorage objectStorage,
    IVehiclePeriodSummaryCalculator summaryCalculator,
    IValidator<GetVehicleInput> validator) : IGetVehicleUseCase
{
    public async Task<Result<GetVehicleOutput>> ExecuteAsync(
        GetVehicleInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<GetVehicleOutput>.Failure(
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
            return Result<GetVehicleOutput>.Failure(profile.Status, profile.Messages);
        }

        var ownership = await VehicleOwnershipAccess.FindActiveAsync(
            ownershipReadRepository,
            input.VehicleId,
            profile.Data!.Id,
            cancellationToken);
        if (ownership is null)
        {
            return NotFound();
        }

        var vehicle = await vehicleReadRepository.GetByIdAsync(input.VehicleId, cancellationToken);
        if (vehicle is null)
        {
            return NotFound();
        }

        var activities = await activityReadRepository.ListAsync(
            activity => activity.VehicleId == vehicle.Id && activity.EndedOn == null,
            cancellationToken);
        var currentActivity = activities.FirstOrDefault();

        var names = await VehicleNaming.ResolveAsync(
            trimReadRepository,
            modelReadRepository,
            makeReadRepository,
            vehicle.TrimId,
            vehicle.MakeId,
            vehicle.ModelId,
            cancellationToken,
            vehicle.CustomMake,
            vehicle.CustomModel);

        var (from, to) = ColombiaCalendar.CurrentMonthRange();
        var periodSummary = await summaryCalculator.CalculateAsync(
            vehicle.Id,
            from,
            to,
            cancellationToken);
        var photoUrl = await VehiclePhotoResolver.ResolveUrlAsync(
            attachmentReadRepository,
            objectStorage,
            vehicle.Id,
            cancellationToken);

        return Result<GetVehicleOutput>.Success(new GetVehicleOutput
        {
            Vehicle = VehicleMapper.ToDetailItem(
                vehicle,
                names,
                currentActivity,
                ownership,
                MonthSummaryItem.FromPeriodSummary(periodSummary),
                photoUrl)
        });
    }

    private static Result<GetVehicleOutput> NotFound() =>
        Result<GetVehicleOutput>.Failure(
            ResultStatus.NotFound,
            new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
}
