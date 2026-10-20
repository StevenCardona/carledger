using CarLedger.WebServices.Application.Incomes.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Incomes;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using CarLedger.WebServices.Domain.ValueObjects;
using FluentValidation;

namespace CarLedger.WebServices.Application.Incomes.UseCases.CreateIncome;

public sealed class CreateIncomeUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IRepository<Vehicle> vehicleRepository,
    IReadOnlyRepository<VehicleActivity> activityReadRepository,
    IRepository<Income> incomeRepository,
    IUnitOfWork unitOfWork,
    IVehicleSummaryCache summaryCache,
    IValidator<CreateIncomeInput> validator) : ICreateIncomeUseCase
{
    public async Task<Result<CreateIncomeOutput>> ExecuteAsync(
        CreateIncomeInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CreateIncomeOutput>.Failure(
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
            return Result<CreateIncomeOutput>.Failure(profile.Status, profile.Messages);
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

        var vehicle = await vehicleRepository.GetByIdAsync(input.VehicleId, cancellationToken);
        if (vehicle is null)
        {
            return NotFound();
        }

        var today = ColombiaCalendar.Today();
        if (input.Date > today)
        {
            return Result<CreateIncomeOutput>.Failure(
                ResultStatus.ValidationError,
                new Message("DATE_IN_FUTURE", "Income date cannot be in the future."));
        }

        if (input.Odometer is not null && input.Odometer.Value < vehicle.CurrentOdometer)
        {
            return Result<CreateIncomeOutput>.Failure(
                ResultStatus.ValidationError,
                new Message(
                    "ODOMETER_REGRESSION",
                    "Odometer cannot be less than the vehicle current odometer."));
        }

        var activityResult = await ResolveActivityAsync(input, cancellationToken);
        if (!activityResult.IsSuccess)
        {
            return Result<CreateIncomeOutput>.Failure(activityResult.Status, activityResult.Messages);
        }

        var income = new Income
        {
            Id = Guid.NewGuid(),
            VehicleId = input.VehicleId,
            ActivityId = activityResult.Data!,
            Amount = new Money(
                input.Amount,
                string.IsNullOrWhiteSpace(input.Currency)
                    ? Money.DefaultCurrency
                    : input.Currency),
            EventDate = input.Date,
            Odometer = input.Odometer,
            Period = IncomePeriods.Normalize(input.Period),
            Description = NormalizeOptional(input.Description)
        };

        incomeRepository.Add(income);

        if (input.Odometer is not null && input.Odometer.Value > vehicle.CurrentOdometer)
        {
            vehicle.CurrentOdometer = input.Odometer.Value;
            vehicleRepository.Update(vehicle);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await summaryCache.InvalidateAsync(input.VehicleId, cancellationToken);

        return Result<CreateIncomeOutput>.Success(new CreateIncomeOutput
        {
            Income = IncomeMapper.ToItem(income)
        });
    }

    private async Task<Result<Guid>> ResolveActivityAsync(
        CreateIncomeInput input,
        CancellationToken cancellationToken)
    {
        if (input.ActivityId is not null)
        {
            var activity = await activityReadRepository.GetByIdAsync(
                input.ActivityId.Value,
                cancellationToken);
            if (activity is null || activity.VehicleId != input.VehicleId)
            {
                return Result<Guid>.Failure(
                    ResultStatus.ValidationError,
                    new Message(
                        "ACTIVITY_INVALID",
                        "Activity does not belong to this vehicle."));
            }

            return Result<Guid>.Success(activity.Id);
        }

        var current = await activityReadRepository.ListAsync(
            activity => activity.VehicleId == input.VehicleId && activity.EndedOn == null,
            cancellationToken);
        var currentActivity = current.FirstOrDefault();
        if (currentActivity is null)
        {
            return Result<Guid>.Failure(
                ResultStatus.ValidationError,
                new Message(
                    "ACTIVITY_NOT_FOUND",
                    "Vehicle has no current activity."));
        }

        return Result<Guid>.Success(currentActivity.Id);
    }

    private static Result<CreateIncomeOutput> NotFound() =>
        Result<CreateIncomeOutput>.Failure(
            ResultStatus.NotFound,
            new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
