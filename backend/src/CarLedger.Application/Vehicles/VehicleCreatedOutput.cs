using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Vehicles;

public record VehicleCreatedOutput(
    Guid Id,
    string Plate,
    string MakeName,
    string LineName,
    int Year,
    VehicleType Type,
    bool IsInUserName);
