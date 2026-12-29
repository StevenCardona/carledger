using CarLedger.Application.Movements.Rules;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Dashboard;

/// <summary>
/// One vehicle in "¿Cuál vehículo te deja más?": what came in, went out, what is left and the result by its use.
/// </summary>
public record VehicleResultOutput(
    Guid VehicleId,
    string Plate,
    string MunicipalityName,
    ServiceType Service,
    string MakeName,
    string LineName,
    Guid? CoverPhotoId,
    VehicleUse Use,
    decimal Received,
    decimal Spent,
    decimal LeftOver,
    MonthlyResult Result);
