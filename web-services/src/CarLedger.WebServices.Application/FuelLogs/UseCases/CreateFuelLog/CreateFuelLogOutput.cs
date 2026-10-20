using CarLedger.WebServices.Application.FuelLogs.Models;

namespace CarLedger.WebServices.Application.FuelLogs.UseCases.CreateFuelLog;

public sealed class CreateFuelLogOutput
{
    public required FuelLogItem FuelLog { get; init; }
}
