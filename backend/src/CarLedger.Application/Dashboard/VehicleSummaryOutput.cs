using CarLedger.Application.Movements.Rules;

namespace CarLedger.Application.Dashboard;

/// <summary>
/// The Resumen of a vehicle for one month: money and result with the previous month, km per gallon, km and cost per
/// km of the month, ownership and usage cost per month (KB §10), spend by category and its pending items.
/// </summary>
public record VehicleSummaryOutput(
    Guid VehicleId,
    int Year,
    int Month,
    decimal Received,
    decimal Spent,
    decimal LeftOver,
    MonthlyResult Result,
    PreviousMonthOutput? Previous,
    decimal? KmPerUnit,
    int? MonthKm,
    decimal? CostPerKm,
    decimal? OwnershipMonthlyCost,
    decimal? UsageMonthlyCost,
    IReadOnlyList<CategoryAmountOutput> ByCategory,
    IReadOnlyList<UpcomingItemOutput> Upcoming);
