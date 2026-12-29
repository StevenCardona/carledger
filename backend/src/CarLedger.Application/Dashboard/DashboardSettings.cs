namespace CarLedger.Application.Dashboard;

/// <summary>
/// The dashboard settings in <c>appsettings.json</c> ("Dashboard"): how many days ahead "Lo que te toca pagar" looks.
/// </summary>
public class DashboardSettings
{
    public const string SectionName = "Dashboard";

    public int ForecastDays { get; set; } = 30;
}
