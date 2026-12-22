namespace CarLedger.Application.Maintenance;

/// <summary>
/// One thing done in a maintenance: a type of the catalog, with a text when the type needs one ("Otro").
/// </summary>
public record MaintenanceItemInput(Guid? MaintenanceTypeId, string? OtherDescription);
