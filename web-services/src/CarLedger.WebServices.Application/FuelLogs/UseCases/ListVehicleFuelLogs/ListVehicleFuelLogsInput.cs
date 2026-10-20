namespace CarLedger.WebServices.Application.FuelLogs.UseCases.ListVehicleFuelLogs;

public sealed class ListVehicleFuelLogsInput
{
    public required string ClerkUserId { get; set; }

    public required Guid VehicleId { get; set; }
}
