using CarLedger.Application.Movements.Rules;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Dashboard;

/// <summary>
/// An active vehicle as the dashboard needs it: what it is, how it is used and since when it is in the app.
/// </summary>
public record DashboardVehicle(
    Guid Id,
    string Plate,
    string MunicipalityName,
    string MakeName,
    string LineName,
    Guid? CoverPhotoId,
    VehicleType Type,
    ServiceType Service,
    VehicleUse Use,
    DateOnly AddedOn);
