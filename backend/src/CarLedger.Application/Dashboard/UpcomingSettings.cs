namespace CarLedger.Application.Dashboard;

/// <summary>
/// The Pendientes settings in <c>appsettings.json</c> ("Upcoming"): a maintenance by km is Por vencer when this many km
/// or fewer are left (KB §11 [por confirmar]).
/// </summary>
public class UpcomingSettings
{
    public const string SectionName = "Upcoming";

    public int SoonKm { get; set; } = 500;
}
