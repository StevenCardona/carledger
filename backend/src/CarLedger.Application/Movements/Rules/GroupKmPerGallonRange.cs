using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Movements.Rules;

/// <summary>
/// The normal km per gallon of a vehicle group (KB §11).
/// </summary>
public class GroupKmPerGallonRange : ValueRange
{
    public VehicleGroup Group { get; set; }
}
