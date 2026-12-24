using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Maintenance.Rules;

/// <summary>
/// Reference maintenance intervals per vehicle group and the workshop comparison threshold, from
/// <c>rules/maintenance.json</c>. Public service vehicles also get the items of <see cref="PublicService"/>.
/// </summary>
public class MaintenanceRules
{
    public string Source { get; set; } = string.Empty;

    public string Note { get; set; } = string.Empty;

    public decimal ComparisonMinDifference { get; set; }

    public List<GroupMaintenanceIntervals> Groups { get; set; } = [];

    public List<MaintenanceInterval> PublicService { get; set; } = [];

    /// <summary>
    /// The reference items of a vehicle: its group's, plus the public service ones when it is public.
    /// </summary>
    public List<MaintenanceInterval> For(VehicleGroup group, ServiceType service)
    {
        List<MaintenanceInterval> items = Groups.First(candidate => candidate.Group == group).Items.ToList();
        if (service == ServiceType.Public)
        {
            foreach (MaintenanceInterval extra in PublicService)
            {
                bool isAlreadyThere = items.Any(item => item.Type == extra.Type);
                if (!isAlreadyThere)
                {
                    items.Add(extra);
                }
            }
        }

        return items;
    }
}
