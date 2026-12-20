using CarLedger.Models.Shared;
using CarLedger.Models.Vehicles;

namespace CarLedger.Models.Maintenance;

/// <summary>
/// A maintenance done to a vehicle (KB §8.1). It also counts as an expense of the maintenance category.
/// </summary>
public class MaintenanceRecord : AuditableEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public DateOnly Date { get; set; }

    public int Km { get; set; }

    public Guid? WorkshopId { get; set; }

    public Workshop? Workshop { get; set; }

    public decimal TotalCost { get; set; }

    public decimal? PartsCost { get; set; }

    public decimal? LaborCost { get; set; }

    public decimal? DurationHours { get; set; }

    public bool IsCorrective { get; set; }

    public string? Note { get; set; }

    public List<MaintenanceRecordItem> Items { get; set; } = [];
}
