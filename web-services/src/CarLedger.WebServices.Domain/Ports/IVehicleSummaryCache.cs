namespace CarLedger.WebServices.Domain.Ports;

/// <summary>
/// Invalidates cached vehicle summary payloads (Redis vehicle-summary domain).
/// </summary>
public interface IVehicleSummaryCache
{
    /// <summary>
    /// Removes all summary cache entries for the vehicle.
    /// Safe no-op when Redis is not configured.
    /// </summary>
    Task InvalidateAsync(Guid vehicleId, CancellationToken cancellationToken = default);
}
