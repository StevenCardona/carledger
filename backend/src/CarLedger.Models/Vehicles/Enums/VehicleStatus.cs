namespace CarLedger.Models.Vehicles;

/// <summary>
/// Vehicle states (KB §4.4). A draft is waiting for its registration card to be verified.
/// </summary>
public enum VehicleStatus
{
    Draft,
    Active,
    Sold,
    Inactive
}
