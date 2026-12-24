namespace CarLedger.Application.Maintenance.Rules;

/// <summary>
/// The latest price at the dearest and at the cheapest workshop for the same maintenance, and the difference in pesos.
/// </summary>
public record WorkshopComparison(
    Guid ExpensiveWorkshopId,
    string ExpensiveWorkshopName,
    decimal ExpensivePrice,
    Guid CheapWorkshopId,
    string CheapWorkshopName,
    decimal CheapPrice,
    decimal Difference);
