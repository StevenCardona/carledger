using CarLedger.WebServices.Application.Dashboard.Models;

namespace CarLedger.WebServices.Application.Dashboard.UseCases.GetDashboard;

/// <summary>Body of <c>GET /dashboard</c> (design §8.2).</summary>
public sealed class GetDashboardOutput
{
    public required PeriodItem Period { get; init; }

    /// <summary><c>personal</c>, <c>withIncome</c> or <c>work</c>.</summary>
    public required string DisplayMode { get; init; }

    public required DashboardTotalsItem Totals { get; init; }

    public required IReadOnlyList<DashboardVehicleItem> Vehicles { get; init; }

    public required IReadOnlyList<DashboardCategoryItem> Categories { get; init; }

    /// <summary>12 items when <c>period=year</c>; empty otherwise.</summary>
    public required IReadOnlyList<DashboardMonthItem> Monthly { get; init; }
}
