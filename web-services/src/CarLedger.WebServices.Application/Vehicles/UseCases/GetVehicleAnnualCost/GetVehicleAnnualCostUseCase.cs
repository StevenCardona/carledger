using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Expenses;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using CarLedger.WebServices.Domain.ValueObjects;
using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicleAnnualCost;

/// <summary>Annual cost estimate and monthly reserve (design B-08).</summary>
public sealed class GetVehicleAnnualCostUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IVehicleAccessService vehicleAccessService,
    IReadOnlyRepository<Vehicle> vehicleReadRepository,
    IReadOnlyRepository<Expense> expenseReadRepository,
    IReadOnlyRepository<ExpenseCategory> categoryReadRepository,
    IReadOnlyRepository<PendingItem> pendingItemReadRepository,
    IValidator<GetVehicleAnnualCostInput> validator) : IGetVehicleAnnualCostUseCase
{
    public async Task<Result<GetVehicleAnnualCostOutput>> ExecuteAsync(
        GetVehicleAnnualCostInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<GetVehicleAnnualCostOutput>.Failure(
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
            return Result<GetVehicleAnnualCostOutput>.Failure(profile.Status, profile.Messages);
        }

        var canView = await vehicleAccessService.CanAsync(
            input.VehicleId,
            profile.Data!.Id,
            VehicleAccessActions.View,
            cancellationToken);
        if (!canView)
        {
            return Result<GetVehicleAnnualCostOutput>.Failure(
                ResultStatus.NotFound,
                new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
        }

        var vehicle = await vehicleReadRepository.GetByIdAsync(input.VehicleId, cancellationToken);
        if (vehicle is null || vehicle.Status != VehicleStatuses.Active)
        {
            return Result<GetVehicleAnnualCostOutput>.Failure(
                ResultStatus.NotFound,
                new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
        }

        var today = ColombiaCalendar.Today();
        var yearAgo = today.AddMonths(-12);
        var expenses = await expenseReadRepository.ListAsync(
            expense =>
                expense.VehicleId == input.VehicleId
                && expense.EventDate >= yearAgo
                && expense.EventDate <= today,
            cancellationToken);
        var categories = await categoryReadRepository.ListAsync(_ => true, cancellationToken);
        var categoryById = categories.ToDictionary(category => category.Id);
        var pending = await pendingItemReadRepository.ListAsync(
            item =>
                item.VehicleId == input.VehicleId
                && item.Status == PendingItemStatuses.Pending,
            cancellationToken);

        var breakdown = new List<AnnualCostBreakdownItem>();

        // Fuel: avg monthly of last 3 complete months × 12
        var threeMonthsAgo = today.AddMonths(-3).AddDays(1 - today.Day);
        var fuelCategoryIds = categories
            .Where(category => category.Code == ExpenseCategoryCodes.Fuel)
            .Select(category => category.Id)
            .ToHashSet();
        var fuelExpenses = expenses
            .Where(expense =>
                fuelCategoryIds.Contains(expense.CategoryId)
                && expense.EventDate >= threeMonthsAgo)
            .ToArray();
        if (fuelExpenses.Length > 0)
        {
            var months = Math.Max(1, fuelExpenses
                .Select(expense => new DateOnly(expense.EventDate.Year, expense.EventDate.Month, 1))
                .Distinct()
                .Count());
            var annual = RoundMoney(fuelExpenses.Sum(expense => expense.Amount.Amount) / months * 12m);
            breakdown.Add(new AnnualCostBreakdownItem
            {
                Code = ExpenseCategoryCodes.Fuel,
                Label = ExpenseCategoryCodes.Label(ExpenseCategoryCodes.Fuel),
                Annual = annual,
                Source = "history"
            });
        }

        // Maintenance: last 12 months ÷ months with history (min 3) × 12
        var maintenanceCategoryIds = categories
            .Where(category => category.Code == ExpenseCategoryCodes.Maintenance)
            .Select(category => category.Id)
            .ToHashSet();
        var maintenanceExpenses = expenses
            .Where(expense => maintenanceCategoryIds.Contains(expense.CategoryId))
            .ToArray();
        if (maintenanceExpenses.Length > 0)
        {
            var monthsWithHistory = Math.Max(
                3,
                maintenanceExpenses
                    .Select(expense => new DateOnly(expense.EventDate.Year, expense.EventDate.Month, 1))
                    .Distinct()
                    .Count());
            var annual = RoundMoney(
                maintenanceExpenses.Sum(expense => expense.Amount.Amount) / monthsWithHistory * 12m);
            breakdown.Add(new AnnualCostBreakdownItem
            {
                Code = ExpenseCategoryCodes.Maintenance,
                Label = ExpenseCategoryCodes.Label(ExpenseCategoryCodes.Maintenance),
                Annual = annual,
                Source = "history"
            });
        }

        // Document concepts from pending estimates
        foreach (var concept in new[]
                 {
                     ExpenseConceptCodes.Soat,
                     ExpenseConceptCodes.Tecnomecanica,
                     ExpenseConceptCodes.VehicleTax,
                     ExpenseConceptCodes.Insurance
                 })
        {
            var item = pending.FirstOrDefault(pendingItem => pendingItem.ConceptCode == concept);
            if (item?.EstimatedAmount is decimal estimated && estimated > 0)
            {
                var months = item.RepeatEveryMonths is > 0 ? item.RepeatEveryMonths.Value : 12;
                var annual = RoundMoney(estimated * (12m / months));
                breakdown.Add(new AnnualCostBreakdownItem
                {
                    Code = concept,
                    Label = ExpenseConceptCodes.LabelFor(concept),
                    Annual = annual,
                    Source = "pending"
                });
                continue;
            }

            var last = expenses
                .Where(expense => expense.ConceptCode == concept)
                .OrderByDescending(expense => expense.EventDate)
                .FirstOrDefault();
            if (last is not null)
            {
                breakdown.Add(new AnnualCostBreakdownItem
                {
                    Code = concept,
                    Label = ExpenseConceptCodes.LabelFor(concept),
                    Annual = RoundMoney(last.Amount.Amount),
                    Source = "history"
                });
            }
        }

        var annualEstimate = RoundMoney(breakdown.Sum(item => item.Annual));
        // Design B-08: monthly reserve = annual ÷ 12, rounded to thousands of COP.
        var monthlyReserve = RoundToThousands(annualEstimate / 12m);

        return Result<GetVehicleAnnualCostOutput>.Success(new GetVehicleAnnualCostOutput
        {
            AnnualEstimate = annualEstimate,
            MonthlyReserve = monthlyReserve,
            Currency = Money.DefaultCurrency,
            Breakdown = breakdown
        });
    }

    private static decimal RoundMoney(decimal value) =>
        Math.Round(value, 0, MidpointRounding.AwayFromZero);

    private static decimal RoundToThousands(decimal value) =>
        Math.Round(value / 1000m, MidpointRounding.AwayFromZero) * 1000m;
}
