namespace CarLedger.Models.Vehicles;

/// <summary>
/// Vehicle states (KB §4.4). A vehicle is created already verified, so there is no draft.
/// </summary>
public enum VehicleStatus
{
    Active,
    Sold,
    Inactive
}
