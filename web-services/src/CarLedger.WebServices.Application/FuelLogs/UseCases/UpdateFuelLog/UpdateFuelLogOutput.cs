using CarLedger.WebServices.Application.FuelLogs.Models;

namespace CarLedger.WebServices.Application.FuelLogs.UseCases.UpdateFuelLog;

public sealed class UpdateFuelLogOutput
{
    public required FuelLogItem FuelLog { get; init; }
}
