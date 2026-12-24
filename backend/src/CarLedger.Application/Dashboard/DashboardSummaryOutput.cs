using CarLedger.Application.Movements.Rules;

namespace CarLedger.Application.Dashboard;

/// <summary>
/// The Inicio figures of one month for all active vehicles (KB §10, D-35).
/// </summary>
public record DashboardSummaryOutput(
    int Year,
    int Month,
    decimal Received,
    decimal Spent,
    decimal LeftOver,
    MonthlyResult Result,
    decimal OwedToYou,
    DebtorOutput? MainDebtor,
    decimal YouOwe,
    PreviousMonthOutput? Previous,
    IReadOnlyList<VehicleResultOutput> Vehicles,
    IReadOnlyList<CategoryAmountOutput> ByCategory);
