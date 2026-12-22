namespace CarLedger.Application.Dashboard;

/// <summary>
/// How many Pendientes items there are per kind.
/// </summary>
public record UpcomingKindCounts(int Obligation, int Maintenance, int Licence, int UsefulLife, int Quota);
