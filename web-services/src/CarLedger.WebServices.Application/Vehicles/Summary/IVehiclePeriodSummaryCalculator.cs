namespace CarLedger.WebServices.Application.Vehicles.Summary;

/// <summary>
/// Computes vehicle period summaries from PostgreSQL (no Redis cache in MVP).
/// </summary>
public interface IVehiclePeriodSummaryCalculator
{
    /// <summary>
    /// Aggregates expenses, incomes, and full-tank fuel logs in [from, to] inclusive.
    /// </summary>
    Task<VehiclePeriodSummary> CalculateAsync(
        Guid vehicleId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Batch variant of <see cref="CalculateAsync"/> for list hot paths.
    /// </summary>
    Task<IReadOnlyDictionary<Guid, VehiclePeriodSummary>> CalculateManyAsync(
        IReadOnlyCollection<Guid> vehicleIds,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default);
}
