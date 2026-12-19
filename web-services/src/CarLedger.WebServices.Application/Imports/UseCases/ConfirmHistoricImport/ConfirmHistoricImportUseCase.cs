using CarLedger.WebServices.Application.FuelLogs;
using CarLedger.WebServices.Application.Imports.Models;
using CarLedger.WebServices.Application.Incomes;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Expenses;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Incomes;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using CarLedger.WebServices.Domain.ValueObjects;
using FluentValidation;

namespace CarLedger.WebServices.Application.Imports.UseCases.ConfirmHistoricImport;

/// <summary>Creates movements from a validated import preview (design B-11).</summary>
public sealed class ConfirmHistoricImportUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IVehicleAccessService vehicleAccessService,
    IRepository<Vehicle> vehicleRepository,
    IRepository<HistoricImport> importRepository,
    IRepository<HistoricImportRow> rowRepository,
    IRepository<Expense> expenseRepository,
    IRepository<FuelLog> fuelLogRepository,
    IRepository<Income> incomeRepository,
    IReadOnlyRepository<ExpenseCategory> categoryReadRepository,
    IReadOnlyRepository<VehicleActivity> activityReadRepository,
    IUnitOfWork unitOfWork,
    IVehicleSummaryCache summaryCache,
    IValidator<ConfirmHistoricImportInput> validator) : IConfirmHistoricImportUseCase
{
    public async Task<Result<ConfirmHistoricImportOutput>> ExecuteAsync(
        ConfirmHistoricImportInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ConfirmHistoricImportOutput>.Failure(
                ResultStatus.ValidationError,
                ValidationMessages.From(validation));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<ConfirmHistoricImportOutput>.Failure(profile.Status, profile.Messages);
        }

        var import = await importRepository.GetByIdAsync(input.ImportId, cancellationToken);
        if (import is null)
        {
            return Result<ConfirmHistoricImportOutput>.Failure(
                ResultStatus.NotFound,
                new Message("IMPORT_NOT_FOUND", "La importación no existe."));
        }

        var denial = await VehicleAccessGuard.DenyAsync(
            vehicleAccessService,
            import.VehicleId,
            profile.Data!.Id,
            VehicleAccessActions.RecordMovement,
            cancellationToken);
        if (denial is not null)
        {
            return Result<ConfirmHistoricImportOutput>.Failure(denial.Status, denial.Message);
        }

        if (import.Status != ImportStatuses.Preview)
        {
            return Result<ConfirmHistoricImportOutput>.Failure(
                ResultStatus.UnprocessableEntity,
                new Message("IMPORT_ALREADY_CONFIRMED", "Esta importación ya fue confirmada."));
        }

        var vehicle = await vehicleRepository.GetByIdAsync(import.VehicleId, cancellationToken);
        if (vehicle is null)
        {
            return Result<ConfirmHistoricImportOutput>.Failure(
                ResultStatus.NotFound,
                new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
        }

        var rows = await rowRepository.ListAsync(
            row => row.ImportId == import.Id,
            cancellationToken);
        var validRows = rows
            .Where(row => row.IsValid)
            .OrderBy(row => row.EventDate)
            .ThenBy(row => row.RowNumber)
            .ToArray();
        if (validRows.Length == 0)
        {
            return Result<ConfirmHistoricImportOutput>.Failure(
                ResultStatus.UnprocessableEntity,
                new Message("IMPORT_WITHOUT_VALID_ROWS", "No hay filas válidas para importar."));
        }

        var categories = await categoryReadRepository.ListAsync(_ => true, cancellationToken);
        var categoryByCode = categories.ToDictionary(category => category.Code, StringComparer.Ordinal);
        if (!categoryByCode.TryGetValue(ExpenseCategoryCodes.Fuel, out var fuelCategory))
        {
            return Result<ConfirmHistoricImportOutput>.Failure(
                ResultStatus.ValidationError,
                new Message("FUEL_CATEGORY_MISSING", "No se encontró la categoría de combustible."));
        }

        var activityResult = await IncomeActivityResolver.ResolveAsync(
            activityReadRepository,
            vehicle.Id,
            activityId: null,
            cancellationToken);
        var activityId = activityResult.IsSuccess ? activityResult.Data : null;

        var created = 0;
        foreach (var row in validRows)
        {
            switch (row.RowType)
            {
                case ImportRowTypes.Expense:
                    if (!CreateExpense(row, vehicle.Id, profile.Data.Id, categoryByCode, expenseRepository))
                    {
                        continue;
                    }

                    created++;
                    break;

                case ImportRowTypes.Fuel:
                    CreateFuel(row, vehicle.Id, profile.Data.Id, fuelCategory.Id, expenseRepository, fuelLogRepository);
                    created++;
                    break;

                case ImportRowTypes.Income:
                    CreateIncome(row, vehicle.Id, profile.Data.Id, activityId, incomeRepository);
                    created++;
                    break;
            }

            if (row.OdometerKm is int km)
            {
                VehicleEventGuards.ApplyOdometerBump(vehicle, km);
            }
        }

        import.Status = ImportStatuses.Confirmed;
        importRepository.Update(import);
        vehicleRepository.Update(vehicle);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await summaryCache.InvalidateAsync(vehicle.Id, profile.Data.Id, cancellationToken);

        return Result<ConfirmHistoricImportOutput>.Success(new ConfirmHistoricImportOutput
        {
            Import = ImportMapper.ToPreview(import, rows),
            CreatedCount = created
        });
    }

    private static bool CreateExpense(
        HistoricImportRow row,
        Guid vehicleId,
        Guid userId,
        IReadOnlyDictionary<string, ExpenseCategory> categoryByCode,
        IRepository<Expense> expenseRepository)
    {
        var concept = row.ConceptCode ?? ExpenseConceptCodes.Other;
        var categoryCode = ExpenseConceptCodes.CategoryCodeFor(concept) ?? ExpenseCategoryCodes.Other;
        if (!categoryByCode.TryGetValue(categoryCode, out var category))
        {
            return false;
        }

        var expenseId = Guid.NewGuid();
        expenseRepository.Add(new Expense
        {
            Id = expenseId,
            VehicleId = vehicleId,
            CategoryId = category.Id,
            ConceptCode = concept,
            Amount = new Money(row.Amount ?? 0m, Money.DefaultCurrency),
            EventDate = row.EventDate!.Value,
            Odometer = row.OdometerKm ?? 0,
            Description = row.Description,
            ProviderName = row.ProviderName,
            CreatedByUserId = userId
        });
        row.CreatedExpenseId = expenseId;
        return true;
    }

    private static void CreateFuel(
        HistoricImportRow row,
        Guid vehicleId,
        Guid userId,
        Guid fuelCategoryId,
        IRepository<Expense> expenseRepository,
        IRepository<FuelLog> fuelLogRepository)
    {
        var gallons = row.Gallons ?? 0m;
        var (amount, pricePerGallon) = FuelLogCalculator.Resolve(gallons, row.Amount, pricePerGallon: null);
        var expenseId = Guid.NewGuid();
        var fuelLogId = Guid.NewGuid();

        expenseRepository.Add(new Expense
        {
            Id = expenseId,
            VehicleId = vehicleId,
            CategoryId = fuelCategoryId,
            Amount = new Money(amount, Money.DefaultCurrency),
            EventDate = row.EventDate!.Value,
            Odometer = row.OdometerKm ?? 0,
            Description = FuelLogCalculator.Description(isFullTank: false),
            ProviderName = row.ProviderName,
            CreatedByUserId = userId
        });

        fuelLogRepository.Add(new FuelLog
        {
            Id = fuelLogId,
            VehicleId = vehicleId,
            ExpenseId = expenseId,
            EventDate = row.EventDate!.Value,
            Odometer = row.OdometerKm ?? 0,
            Gallons = gallons,
            PricePerGallon = new Money(pricePerGallon, Money.DefaultCurrency),
            IsFullTank = false,
            FuelType = FuelTypes.Regular,
            CreatedByUserId = userId
        });

        row.CreatedExpenseId = expenseId;
        row.CreatedFuelLogId = fuelLogId;
    }

    private static void CreateIncome(
        HistoricImportRow row,
        Guid vehicleId,
        Guid userId,
        Guid? activityId,
        IRepository<Income> incomeRepository)
    {
        var incomeId = Guid.NewGuid();
        incomeRepository.Add(new Income
        {
            Id = incomeId,
            VehicleId = vehicleId,
            ActivityId = activityId,
            Amount = new Money(row.Amount ?? 0m, Money.DefaultCurrency),
            EventDate = row.EventDate!.Value,
            Odometer = row.OdometerKm,
            Description = row.Description,
            CreatedByUserId = userId
        });
        row.CreatedIncomeId = incomeId;
    }
}
