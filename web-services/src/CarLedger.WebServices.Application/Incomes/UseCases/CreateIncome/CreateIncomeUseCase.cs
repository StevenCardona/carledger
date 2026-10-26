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

        var futureDate = VehicleEventGuards.RejectFutureDate(
            input.Date,
            "Income date cannot be in the future.");
        if (futureDate is not null)
        {
            return Result<CreateIncomeOutput>.Failure(ResultStatus.ValidationError, futureDate);
        }

        var odometerError = VehicleEventGuards.RejectOdometerRegression(
            input.Odometer,
            vehicle.CurrentOdometer);
        if (odometerError is not null)
        {
            return Result<CreateIncomeOutput>.Failure(ResultStatus.ValidationError, odometerError);
        }

        var activityResult = await IncomeActivityResolver.ResolveAsync(
            activityReadRepository,
            input.VehicleId,
            input.ActivityId,
            cancellationToken);
        if (!activityResult.IsSuccess)
        {
            return Result<CreateIncomeOutput>.Failure(activityResult.Status, activityResult.Messages);
        }

        var income = new Income
        {
            Id = Guid.NewGuid(),
            VehicleId = input.VehicleId,
            ActivityId = activityResult.Data,
            Amount = new Money(
                input.Amount,
                string.IsNullOrWhiteSpace(input.Currency)
                    ? Money.DefaultCurrency
                    : input.Currency),
            EventDate = input.Date,
            Odometer = input.Odometer,
            Period = NormalizePeriod(input.Period),
            Description = NormalizeOptional(input.Description),
            CreatedByUserId = profile.Data!.Id
        };

        incomeRepository.Add(income);

        if (VehicleEventGuards.ApplyOdometerBump(vehicle, input.Odometer))
        {
            vehicleRepository.Update(vehicle);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await summaryCache.InvalidateAsync(input.VehicleId, profile.Data.Id, cancellationToken);

        return Result<CreateIncomeOutput>.Success(new CreateIncomeOutput
        {
            Income = IncomeMapper.ToItem(income)
        });
    }

    private static Result<CreateIncomeOutput> NotFound() =>
        Result<CreateIncomeOutput>.Failure(
            ResultStatus.NotFound,
            new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));

    private static string? NormalizePeriod(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : IncomePeriods.Normalize(value);

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
