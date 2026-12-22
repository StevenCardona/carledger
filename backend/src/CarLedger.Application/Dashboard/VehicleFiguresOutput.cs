using CarLedger.Application.Movements.Rules;

namespace CarLedger.Application.Dashboard;

/// <summary>
/// The month figures of a vehicle card: spent, received, the result by use, the latest km per gallon and the most
/// urgent pending item (for the tag on the photo; null when nothing is Vencido or Por vencer).
/// </summary>
public record VehicleFiguresOutput(
    decimal Spent,
    decimal Received,
    MonthlyResult Result,
    decimal? KmPerUnit,
    UpcomingItemOutput? MostUrgent);
