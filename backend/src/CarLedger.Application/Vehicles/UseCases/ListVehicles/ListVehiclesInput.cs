using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Vehicles.UseCases.ListVehicles;

/// <summary>
/// Filters and page of the vehicle list. Without a status only active vehicles are listed.
/// </summary>
public record ListVehiclesInput(
    VehicleStatus? Status,
    VehicleType? Type,
    int Page = 1,
    int PageSize = 20,
    string? Month = null);
