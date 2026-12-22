namespace CarLedger.Application.Dashboard;

/// <summary>
/// Money of one vehicle in one month: received (incomes and incoming quotas) or spent in an expense category.
/// </summary>
public record VehicleMoney(Guid VehicleId, int Year, int Month, string? CategoryCode, bool IsReceived, decimal Amount);
