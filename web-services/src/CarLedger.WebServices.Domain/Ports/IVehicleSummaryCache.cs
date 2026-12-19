namespace CarLedger.WebServices.Domain.Ports;

/// <summary>
/// Invalidates cached summary and dashboard payloads after vehicle mutations (F1-02).
/// </summary>
public interface IVehicleSummaryCache
{
    /// <summary>
    /// Removes <c>summary:{vehicleId}:*</c> and <c>dashboard:{userId}:*</c>.
    /// Safe no-op when Redis is not configured.
    /// </summary>
    Task InvalidateAsync(
        Guid vehicleId,
        Guid userId,
        CancellationToken cancellationToken = default);
}
