using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Vehicles.Rules;

/// <summary>
/// A type of vehicle the user can register (KB §4.1): its group, the RUNT classes it covers and the services it can have.
/// </summary>
public class VehicleTypeRule
{
    public VehicleType Code { get; set; }

    public string Name { get; set; } = string.Empty;

    public VehicleGroup Group { get; set; }

    public List<string> Classes { get; set; } = [];

    public List<ServiceType> Services { get; set; } = [];
}
