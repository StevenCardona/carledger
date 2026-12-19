using CarLedger.WebServices.Application.Vehicles.Models;

namespace CarLedger.WebServices.Application.Vehicles.Summary;

/// <summary>Vehicle health indicator (design B-10).</summary>
public interface IVehicleHealthCalculator
{
    /// <summary>
    /// Returns the health of the vehicle as of <paramref name="today"/>, or null when it has fewer than
    /// 6 months of maintenance history.
    /// </summary>
    Task<VehicleHealthItem?> CalculateAsync(
        Guid vehicleId,
        DateOnly today,
        CancellationToken cancellationToken = default);
}
