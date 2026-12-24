using CarLedger.Application.Movements.Rules;

namespace CarLedger.Application.Dashboard;

/// <summary>
/// One vehicle in "¿Cuál vehículo te deja más?": what came in, went out, what is left and the result by its use.
/// </summary>
public record VehicleResultOutput(
    Guid VehicleId,
    string Plate,
    string MakeName,
    string LineName,
    VehicleUse Use,
    decimal Received,
    decimal Spent,
    decimal LeftOver,
    MonthlyResult Result);
