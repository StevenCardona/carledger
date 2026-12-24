namespace CarLedger.Application.Dashboard.UseCases.ListUpcoming;

/// <summary>
/// Pendientes filters: <c>status</c> is a comma list of <c>overdue</c>, <c>soon</c>, <c>ok</c> (default
/// <c>overdue,soon</c>, D-32); <c>kind</c> a comma list of the kinds; <c>vehicleId</c> keeps that vehicle's items.
/// </summary>
public record ListUpcomingInput(string? Status, string? Kind, Guid? VehicleId);
