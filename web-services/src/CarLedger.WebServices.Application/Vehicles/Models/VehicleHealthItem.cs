namespace CarLedger.WebServices.Application.Vehicles.Models;

/// <summary>Vehicle health indicator returned inside the vehicle summary (design B-10).</summary>
public sealed class VehicleHealthItem
{
    /// <summary><c>ok</c>, <c>attention</c> or <c>high</c> (see <c>VehicleHealthLevels</c>).</summary>
    public required string Level { get; init; }

    /// <summary>
    /// Corrective share of the maintenance spending of the last 6 months (0–1);
    /// null when there was no maintenance spending in that window.
    /// </summary>
    public decimal? CorrectiveShare { get; init; }

    /// <summary>
    /// Maintenance cost per km of the last 3 months divided by the one of the previous 9 months
    /// (e.g. 1.8 = 1.8 times); null when either window lacks km or cost.
    /// </summary>
    public decimal? MaintenanceCostPerKmTrend { get; init; }
}
