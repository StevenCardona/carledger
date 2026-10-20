using CarLedger.WebServices.Application.FuelLogs.Models;

namespace CarLedger.WebServices.Application.FuelLogs.UseCases.ListVehicleFuelLogs;

public sealed class ListVehicleFuelLogsOutput
{
    public required IReadOnlyList<FuelLogItem> Items { get; init; }
}
