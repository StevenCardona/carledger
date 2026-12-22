namespace CarLedger.Application.Dashboard;

/// <summary>
/// Pendientes: the items of the asked statuses and kinds, the counts for the filters (per status with the kind filter
/// applied, per kind with the status filter applied) and the menu badge (Vencido + Por vencer of all vehicles).
/// </summary>
public record UpcomingOutput(
    IReadOnlyList<UpcomingItemOutput> Items,
    UpcomingStatusCounts ByStatus,
    UpcomingKindCounts ByKind,
    int Badge);
