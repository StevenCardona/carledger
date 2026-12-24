using CarLedger.Application.Shared.Results;

namespace CarLedger.Application.Dashboard;

/// <summary>
/// Expected failures of the dashboard, Pendientes and tips, with Spanish text ready to show.
/// </summary>
public static class DashboardErrors
{
    public static Error InvalidMonth()
    {
        Error error = Error.Validation("dashboard.invalid_month", "Revisa el mes: debe ser año-mes, por ejemplo 2026-12.", new { field = "month" });

        return error;
    }

    public static Error InvalidMonths()
    {
        Error error = Error.Validation(
            "dashboard.invalid_months",
            $"Revisa cuántos meses: de 1 a {MonthPeriod.MaxTrendMonths}.",
            new { field = "months" });

        return error;
    }

    public static Error InvalidFilter(string field)
    {
        Error error = Error.Validation("upcoming.invalid_filter", "Uno de los filtros no existe.", new { field });

        return error;
    }

    public static Error InvalidTipKey()
    {
        Error error = Error.Validation("tip.invalid_key", "Ese consejo no existe.", new { field = "key" });

        return error;
    }
}
