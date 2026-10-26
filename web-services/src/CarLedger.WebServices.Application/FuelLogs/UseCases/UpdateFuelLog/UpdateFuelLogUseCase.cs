using CarLedger.WebServices.Application.FuelLogs.Models;
using CarLedger.WebServices.Application.Providers;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Expenses;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Providers;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using CarLedger.WebServices.Domain.ValueObjects;
using FluentValidation;

namespace CarLedger.WebServices.Application.FuelLogs.UseCases.UpdateFuelLog;

public sealed class UpdateFuelLogUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IVehicleAccessService vehicleAccessService,
    IRepository<Vehicle> vehicleRepository,
    IRepository<Expense> expenseRepository,
    IRepository<FuelLog> fuelLogRepository,
    IRepository<Provider> providerRepository,
    IUnitOfWork unitOfWork,
    IVehicleSummaryCache summaryCache,
    IValidator<UpdateFuelLogInput> validator) : IUpdateFuelLogUseCase
{
    public async Task<Result<UpdateFuelLogOutput>> ExecuteAsync(
        UpdateFuelLogInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<UpdateFuelLogOutput>.Failure(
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
            return Result<UpdateFuelLogOutput>.Failure(profile.Status, profile.Messages);
        }

        var fuelLog = await fuelLogRepository.GetByIdAsync(input.FuelLogId, cancellationToken);
        if (fuelLog is null)
        {
            return NotFound();
        }

        var canEdit = await vehicleAccessService.CanAsync(
            fuelLog.VehicleId,
            profile.Data!.Id,
            VehicleAccessActions.EditAnyMovement,
            cancellationToken);
        if (!canEdit)
        {
            var canEditOwn = await vehicleAccessService.CanAsync(
                fuelLog.VehicleId,
                profile.Data.Id,
                VehicleAccessActions.EditOwnMovement,
                cancellationToken);
            if (!canEditOwn || fuelLog.CreatedByUserId != profile.Data.Id)
            {
                return NotFound();
            }
        }

        var vehicle = await vehicleRepository.GetByIdAsync(fuelLog.VehicleId, cancellationToken);
        var expense = await expenseRepository.GetByIdAsync(fuelLog.ExpenseId, cancellationToken);
        if (vehicle is null || expense is null)
        {
            return NotFound();
        }

        var futureDate = VehicleEventGuards.RejectFutureDate(
            input.Date,
            "La fecha del tanqueo no puede ser futura.");
        if (futureDate is not null)
        {
            return Result<UpdateFuelLogOutput>.Failure(ResultStatus.ValidationError, futureDate);
        }

        var odometerError = VehicleEventGuards.RejectOdometerRegression(
            input.Odometer,
            vehicle.CurrentOdometer,
            allowIfEquals: fuelLog.Odometer);
        if (odometerError is not null)
        {
            return Result<UpdateFuelLogOutput>.Failure(ResultStatus.ValidationError, odometerError);
        }

        var (amount, pricePerGallon) = FuelLogCalculator.Resolve(
            input.Gallons,
            input.Amount,
            input.PricePerGallon);

        var station = await ProviderResolver.ResolveAsync(
            providerRepository,
            input.StationProviderId ?? fuelLog.StationProviderId,
            input.StationProviderName,
            ProviderTypes.FuelStation,
            profile.Data.CityId,
            profile.Data.Id,
            cancellationToken);

        fuelLog.EventDate = input.Date;
        fuelLog.Odometer = input.Odometer;
        fuelLog.Gallons = input.Gallons;
        fuelLog.PricePerGallon = new Money(pricePerGallon, Money.DefaultCurrency);
        fuelLog.IsFullTank = input.IsFullTank;
        if (!string.IsNullOrWhiteSpace(input.FuelType))
        {
            fuelLog.FuelType = FuelLogCalculator.NormalizeFuelType(input.FuelType);
        }

        if (input.StationProviderId is not null
            || !string.IsNullOrWhiteSpace(input.StationProviderName)
            || station is not null)
        {
            fuelLog.StationProviderId = station?.Id;
            expense.ProviderId = station?.Id;
            expense.ProviderName = station?.Name;
        }

        expense.Amount = new Money(amount, Money.DefaultCurrency);
        expense.EventDate = input.Date;
        expense.Odometer = input.Odometer;
        expense.Description = FuelLogCalculator.Description(input.IsFullTank);

        fuelLogRepository.Update(fuelLog);
        expenseRepository.Update(expense);

        if (VehicleEventGuards.ApplyOdometerBump(vehicle, input.Odometer))
        {
            vehicleRepository.Update(vehicle);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await summaryCache.InvalidateAsync(fuelLog.VehicleId, profile.Data.Id, cancellationToken);

        return Result<UpdateFuelLogOutput>.Success(new UpdateFuelLogOutput
        {
            FuelLog = FuelLogMapper.ToItem(fuelLog, expense)
        });
    }

    private static Result<UpdateFuelLogOutput> NotFound() =>
        Result<UpdateFuelLogOutput>.Failure(
            ResultStatus.NotFound,
            new Message("FUEL_LOG_NOT_FOUND", "Fuel log was not found."));
}
