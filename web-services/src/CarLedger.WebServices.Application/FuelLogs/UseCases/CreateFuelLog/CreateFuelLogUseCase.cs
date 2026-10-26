using CarLedger.WebServices.Application.FuelLogs.Models;
using CarLedger.WebServices.Application.Providers;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Expenses;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Providers;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using CarLedger.WebServices.Domain.ValueObjects;
using FluentValidation;

namespace CarLedger.WebServices.Application.FuelLogs.UseCases.CreateFuelLog;

public sealed class CreateFuelLogUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IVehicleAccessService vehicleAccessService,
    IRepository<Vehicle> vehicleRepository,
    IRepository<Expense> expenseRepository,
    IRepository<FuelLog> fuelLogRepository,
    IRepository<Provider> providerRepository,
    IReadOnlyRepository<ExpenseCategory> categoryReadRepository,
    IUnitOfWork unitOfWork,
    IVehicleSummaryCache summaryCache,
    IValidator<CreateFuelLogInput> validator) : ICreateFuelLogUseCase
{
    private const string FuelCategoryCode = "fuel";

    public async Task<Result<CreateFuelLogOutput>> ExecuteAsync(
        CreateFuelLogInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CreateFuelLogOutput>.Failure(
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
            return Result<CreateFuelLogOutput>.Failure(profile.Status, profile.Messages);
        }

        var canRecord = await vehicleAccessService.CanAsync(
            input.VehicleId,
            profile.Data!.Id,
            VehicleAccessActions.RecordMovement,
            cancellationToken);
        if (!canRecord)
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
            "La fecha del tanqueo no puede ser futura.");
        if (futureDate is not null)
        {
            return Result<CreateFuelLogOutput>.Failure(ResultStatus.ValidationError, futureDate);
        }

        var odometerError = VehicleEventGuards.RejectOdometerRegression(
            input.Odometer,
            vehicle.CurrentOdometer);
        if (odometerError is not null)
        {
            return Result<CreateFuelLogOutput>.Failure(ResultStatus.ValidationError, odometerError);
        }

        var categories = await categoryReadRepository.ListAsync(
            category => category.Code == FuelCategoryCode,
            cancellationToken);
        var fuelCategory = categories.FirstOrDefault();
        if (fuelCategory is null)
        {
            return Result<CreateFuelLogOutput>.Failure(
                ResultStatus.ValidationError,
                new Message("FUEL_CATEGORY_MISSING", "No se encontró la categoría de combustible."));
        }

        var station = await ProviderResolver.ResolveAsync(
            providerRepository,
            input.StationProviderId,
            input.StationProviderName,
            ProviderTypes.FuelStation,
            profile.Data.CityId,
            profile.Data.Id,
            cancellationToken);

        var (amount, pricePerGallon) = FuelLogCalculator.Resolve(
            input.Gallons,
            input.Amount,
            input.PricePerGallon);
        var fuelType = string.IsNullOrWhiteSpace(input.FuelType)
            ? FuelLogCalculator.NormalizeFuelType(vehicle.FuelType)
            : FuelLogCalculator.NormalizeFuelType(input.FuelType);

        var expenseId = Guid.NewGuid();
        var fuelLogId = Guid.NewGuid();

        var expense = new Expense
        {
            Id = expenseId,
            VehicleId = input.VehicleId,
            CategoryId = fuelCategory.Id,
            Amount = new Money(amount, Money.DefaultCurrency),
            EventDate = input.Date,
            Odometer = input.Odometer,
            ConceptCode = null,
            Description = FuelLogCalculator.Description(input.IsFullTank),
            ProviderId = station?.Id,
            ProviderName = station?.Name,
            CreatedByUserId = profile.Data.Id
        };

        var fuelLog = new FuelLog
        {
            Id = fuelLogId,
            VehicleId = input.VehicleId,
            ExpenseId = expenseId,
            EventDate = input.Date,
            Odometer = input.Odometer,
            Gallons = input.Gallons,
            PricePerGallon = new Money(pricePerGallon, Money.DefaultCurrency),
            IsFullTank = input.IsFullTank,
            FuelType = fuelType,
            StationProviderId = station?.Id,
            CreatedByUserId = profile.Data.Id
        };

        expenseRepository.Add(expense);
        fuelLogRepository.Add(fuelLog);

        if (VehicleEventGuards.ApplyOdometerBump(vehicle, input.Odometer))
        {
            vehicleRepository.Update(vehicle);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await summaryCache.InvalidateAsync(input.VehicleId, profile.Data.Id, cancellationToken);

        return Result<CreateFuelLogOutput>.Success(new CreateFuelLogOutput
        {
            FuelLog = FuelLogMapper.ToItem(fuelLog, expense)
        });
    }

    private static Result<CreateFuelLogOutput> NotFound() =>
        Result<CreateFuelLogOutput>.Failure(
            ResultStatus.NotFound,
            new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
}
