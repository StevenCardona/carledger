namespace CarLedger.Application.Dashboard;

/// <summary>
/// How many Pendientes items there are per status.
/// </summary>
public record UpcomingStatusCounts(int Overdue, int DueSoon, int UpToDate);
