namespace CarLedger.Application.Movements;

/// <summary>
/// The filters of a vehicle's history (wireframe 06). Maintenance and incomes join in BC-11 and BC-10.
/// </summary>
public enum HistoryFilter
{
    All,
    Fuel,
    Documents,
    Maintenance,
    Income
}
