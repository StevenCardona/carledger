namespace CarLedger.Application.Maintenance;

/// <summary>
/// One thing done in a maintenance, with the type's name.
/// </summary>
public record MaintenanceRecordItemOutput(Guid MaintenanceTypeId, string Code, string Name, string? OtherDescription);
