using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Maintenance.Rules;

/// <summary>
/// The reference maintenance items of one vehicle group.
/// </summary>
public class GroupMaintenanceIntervals
{
    public VehicleGroup Group { get; set; }

    public List<MaintenanceInterval> Items { get; set; } = [];
}
