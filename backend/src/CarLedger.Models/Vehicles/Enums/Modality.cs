namespace CarLedger.Models.Vehicles;

/// <summary>
/// What the vehicle is used for (KB §4.2). A vehicle has one at a time.
/// </summary>
public enum Modality
{
    PersonalUse,
    RideHailing,
    Delivery,
    SelfDriveRental,
    OwnCargo,
    Taxi,
    UrbanCollective,
    Intercity,
    SpecialSchool,
    SpecialCorporate,
    SpecialTourism,
    PublicCargo
}
