namespace CarLedger.WebServices.Application.Dashboard.Engine;

/// <summary>
/// Single calculation engine (design §6.6) shared by the dashboard, vehicle summary and vehicle lists.
/// </summary>
public interface IPeriodResultsEngine
{
    /// <summary>
    /// Loads everything needed to compute any period that ends on or before <paramref name="upTo"/>
    /// for the given vehicles (events, activities, class, categories, odometer changes).
    /// </summary>
    Task<PeriodDataSet> LoadAsync(
        IReadOnlyCollection<Guid> vehicleIds,
        DateOnly upTo,
        CancellationToken cancellationToken = default);
}
