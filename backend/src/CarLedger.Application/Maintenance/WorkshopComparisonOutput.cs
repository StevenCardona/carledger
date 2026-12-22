namespace CarLedger.Application.Maintenance;

/// <summary>
/// For one maintenance type of the vehicle: the latest price at the dearest and at the cheapest workshop, and how much
/// more the dearest cost ("te salió $40.000 más caro").
/// </summary>
public record WorkshopComparisonOutput(
    Guid MaintenanceTypeId,
    string Code,
    string Name,
    Guid ExpensiveWorkshopId,
    string ExpensiveWorkshopName,
    decimal ExpensivePrice,
    Guid CheapWorkshopId,
    string CheapWorkshopName,
    decimal CheapPrice,
    decimal Difference);
