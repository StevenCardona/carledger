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

        var futureDate = VehicleEventGuards.RejectFutureDate(
            input.Date,
            "Income date cannot be in the future.");
        if (futureDate is not null)
        {
            return Result<UpdateIncomeOutput>.Failure(ResultStatus.ValidationError, futureDate);
        }

        var odometerError = VehicleEventGuards.RejectOdometerRegression(
            input.Odometer,
            vehicle.CurrentOdometer,
            allowIfEquals: income.Odometer);
        if (odometerError is not null)
        {
            return Result<UpdateIncomeOutput>.Failure(ResultStatus.ValidationError, odometerError);
        }

        var activityResult = await IncomeActivityResolver.ResolveAsync(
            activityReadRepository,
            income.VehicleId,
            input.ActivityId,
            cancellationToken);
        if (!activityResult.IsSuccess)
        {
            return Result<UpdateIncomeOutput>.Failure(activityResult.Status, activityResult.Messages);
        }

        income.ActivityId = activityResult.Data;
        income.Amount = new Money(
            input.Amount,
            string.IsNullOrWhiteSpace(input.Currency)
                ? Money.DefaultCurrency
                : input.Currency);
        income.EventDate = input.Date;
        income.Odometer = input.Odometer;
        income.Period = string.IsNullOrWhiteSpace(input.Period) ? null : IncomePeriods.Normalize(input.Period);
        income.Description = NormalizeOptional(input.Description);

        incomeRepository.Update(income);

        if (VehicleEventGuards.ApplyOdometerBump(vehicle, input.Odometer))
        {
            vehicleRepository.Update(vehicle);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await summaryCache.InvalidateAsync(income.VehicleId, profile.Data.Id, cancellationToken);

        return Result<UpdateIncomeOutput>.Success(new UpdateIncomeOutput
        {
            Income = IncomeMapper.ToItem(income)
        });
    }

    private static Result<UpdateIncomeOutput> NotFound() =>
        Result<UpdateIncomeOutput>.Failure(
            ResultStatus.NotFound,
            new Message("INCOME_NOT_FOUND", "Income was not found."));

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
