using CarLedger.WebServices.Application.Dashboard.Engine;
using CarLedger.WebServices.Application.Vehicles.Models;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Expenses;
using CarLedger.WebServices.Domain.Ports;

namespace CarLedger.WebServices.Application.Vehicles.Summary;

/// <summary>
/// Design B-10, only with at least 6 months of maintenance history:
/// <list type="bullet">
/// <item><c>attention</c> when the maintenance cost per km of the last 3 months is above 1.5 times the one
/// of the previous 9 months, or the corrective spending is at least 50% of the maintenance spending of the
/// last 6 months.</item>
/// <item><c>high</c> when that cost per km ratio is above 2 times.</item>
/// <item><c>ok</c> otherwise.</item>
/// </list>
/// </summary>
public sealed class VehicleHealthCalculator(
    IPeriodResultsEngine engine,
    IReadOnlyRepository<Expense> expenseReadRepository,
    IReadOnlyRepository<MaintenanceRecord> maintenanceReadRepository,
    IReadOnlyRepository<ExpenseCategory> categoryReadRepository)
    : IVehicleHealthCalculator
{
    public const int MinimumHistoryMonths = 6;
    public const decimal AttentionRatio = 1.5m;
    public const decimal HighRatio = 2m;
    public const decimal AttentionCorrectiveShare = 0.5m;

    public async Task<VehicleHealthItem?> CalculateAsync(
        Guid vehicleId,
        DateOnly today,
        CancellationToken cancellationToken = default)
    {
        var maintenanceCategories = await categoryReadRepository.ListAsync(
            category => category.Code == ExpenseCategoryCodes.Maintenance,
            cancellationToken);
        var categoryIds = maintenanceCategories.Select(category => category.Id).ToHashSet();
        if (categoryIds.Count == 0)
        {
            return null;
        }

        var expenses = await expenseReadRepository.ListAsync(
            expense => expense.VehicleId == vehicleId
                && categoryIds.Contains(expense.CategoryId)
                && expense.EventDate <= today,
            cancellationToken);
        if (expenses.Count == 0)
        {
            return null;
        }

        var oldest = expenses.Min(expense => expense.EventDate);
        if (oldest > today.AddMonths(-MinimumHistoryMonths))
        {
            return null;
        }

        var recentFrom = today.AddMonths(-3).AddDays(1);
        var previousFrom = today.AddMonths(-12).AddDays(1);
        var previousTo = today.AddMonths(-3);
        var sixMonthsFrom = today.AddMonths(-6).AddDays(1);

        var recentCost = Sum(expenses, recentFrom, today);
        var previousCost = Sum(expenses, previousFrom, previousTo);

        var correctiveShare = await CorrectiveShareAsync(expenses, sixMonthsFrom, today, cancellationToken);

        var dataSet = await engine.LoadAsync([vehicleId], today, cancellationToken);
        var recentKm = dataSet.Compute(vehicleId, recentFrom, today).Km;
        var previousKm = dataSet.Compute(vehicleId, previousFrom, previousTo).Km;

        decimal? trend = null;
        if (recentKm > 0 && previousKm > 0 && previousCost > 0)
        {
            var recentPerKm = recentCost / recentKm;
            var previousPerKm = previousCost / previousKm;
            trend = Math.Round(recentPerKm / previousPerKm, 2, MidpointRounding.AwayFromZero);
        }

        var level = VehicleHealthLevels.Ok;
        if (trend is { } ratio && ratio > HighRatio)
        {
            level = VehicleHealthLevels.High;
        }
        else if ((trend is { } attentionRatio && attentionRatio > AttentionRatio)
            || (correctiveShare is { } share && share >= AttentionCorrectiveShare))
        {
            level = VehicleHealthLevels.Attention;
        }

        return new VehicleHealthItem
        {
            Level = level,
            CorrectiveShare = correctiveShare,
            MaintenanceCostPerKmTrend = trend
        };
    }

    private async Task<decimal?> CorrectiveShareAsync(
        IReadOnlyList<Expense> expenses,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken)
    {
        var window = expenses
            .Where(expense => expense.EventDate >= from && expense.EventDate <= to)
            .ToArray();
        var total = window.Sum(expense => expense.Amount.Amount);
        if (total <= 0)
        {
            return null;
        }

        var ids = window.Select(expense => expense.Id).ToHashSet();
        var correctiveRecords = await maintenanceReadRepository.ListAsync(
            record => ids.Contains(record.ExpenseId)
                && record.MaintenanceType == MaintenanceTypes.Corrective,
            cancellationToken);
        var correctiveIds = correctiveRecords.Select(record => record.ExpenseId).ToHashSet();
        var corrective = window
            .Where(expense => expense.IsCorrective || correctiveIds.Contains(expense.Id))
            .Sum(expense => expense.Amount.Amount);

        return Math.Round(corrective / total, 2, MidpointRounding.AwayFromZero);
    }

    private static decimal Sum(IEnumerable<Expense> expenses, DateOnly from, DateOnly to) =>
        expenses
            .Where(expense => expense.EventDate >= from && expense.EventDate <= to)
            .Sum(expense => expense.Amount.Amount);
}
