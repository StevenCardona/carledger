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

namespace CarLedger.WebServices.Application.Incomes.UseCases.UpdateIncome;

public sealed class UpdateIncomeUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IRepository<Vehicle> vehicleRepository,
    IReadOnlyRepository<VehicleActivity> activityReadRepository,
    IRepository<Income> incomeRepository,
    IUnitOfWork unitOfWork,
    IVehicleSummaryCache summaryCache,
    IValidator<UpdateIncomeInput> validator) : IUpdateIncomeUseCase
{
    public async Task<Result<UpdateIncomeOutput>> ExecuteAsync(
        UpdateIncomeInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<UpdateIncomeOutput>.Failure(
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
            return Result<UpdateIncomeOutput>.Failure(profile.Status, profile.Messages);
        }

        var income = await incomeRepository.GetByIdAsync(input.IncomeId, cancellationToken);
        if (income is null)
        {
            return NotFound();
        }

        var ownership = await VehicleOwnershipAccess.FindActiveAsync(
            ownershipReadRepository,
            income.VehicleId,
            profile.Data!.Id,
            cancellationToken);
        if (ownership is null)
        {
            return NotFound();
        }

        var vehicle = await vehicleRepository.GetByIdAsync(income.VehicleId, cancellationToken);
        if (vehicle is null)
        {
            return NotFound();
        }

        var today = ColombiaCalendar.Today();
        if (input.Date > today)
        {
            return Result<UpdateIncomeOutput>.Failure(
                ResultStatus.ValidationError,
                new Message("DATE_IN_FUTURE", "Income date cannot be in the future."));
        }

        if (input.Odometer is not null
            && input.Odometer.Value < vehicle.CurrentOdometer
            && input.Odometer != income.Odometer)
        {
            return Result<UpdateIncomeOutput>.Failure(
                ResultStatus.ValidationError,
                new Message(
                    "ODOMETER_REGRESSION",
                    "Odometer cannot be less than the vehicle current odometer."));
        }

        var activityResult = await ResolveActivityAsync(input, income.VehicleId, cancellationToken);
        if (!activityResult.IsSuccess)
        {
            return Result<UpdateIncomeOutput>.Failure(activityResult.Status, activityResult.Messages);
        }

        income.ActivityId = activityResult.Data!;
        income.Amount = new Money(
            input.Amount,
            string.IsNullOrWhiteSpace(input.Currency)
                ? Money.DefaultCurrency
                : input.Currency);
        income.EventDate = input.Date;
        income.Odometer = input.Odometer;
        income.Period = IncomePeriods.Normalize(input.Period);
        income.Description = NormalizeOptional(input.Description);

        incomeRepository.Update(income);

        if (input.Odometer is not null && input.Odometer.Value > vehicle.CurrentOdometer)
        {
            vehicle.CurrentOdometer = input.Odometer.Value;
            vehicleRepository.Update(vehicle);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await summaryCache.InvalidateAsync(income.VehicleId, cancellationToken);

        return Result<UpdateIncomeOutput>.Success(new UpdateIncomeOutput
        {
            Income = IncomeMapper.ToItem(income)
        });
    }

    private async Task<Result<Guid>> ResolveActivityAsync(
        UpdateIncomeInput input,
        Guid vehicleId,
        CancellationToken cancellationToken)
    {
        if (input.ActivityId is not null)
        {
            var activity = await activityReadRepository.GetByIdAsync(
                input.ActivityId.Value,
                cancellationToken);
            if (activity is null || activity.VehicleId != vehicleId)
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
            activity => activity.VehicleId == vehicleId && activity.EndedOn == null,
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

    private static Result<UpdateIncomeOutput> NotFound() =>
        Result<UpdateIncomeOutput>.Failure(
            ResultStatus.NotFound,
            new Message("INCOME_NOT_FOUND", "Income was not found."));

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
