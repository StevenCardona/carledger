namespace CarLedger.Application.Maintenance;

/// <summary>
/// Where the last maintenance of a plan item comes from: a record, or the date the user entered ("¿Cuándo fue el
/// último?").
/// </summary>
public enum MaintenanceLastSource
{
    Record,
    Entered
}
