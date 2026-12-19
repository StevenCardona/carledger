namespace CarLedger.WebServices.Application.IncomeSchedules.UseCases.ListVehicleIncomeSchedules;

public sealed class ListVehicleIncomeSchedulesInput
{
    /// <summary>Set by the API from the JWT.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid VehicleId { get; set; }
}