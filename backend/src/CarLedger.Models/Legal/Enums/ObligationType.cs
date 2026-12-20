namespace CarLedger.Models.Legal;

/// <summary>
/// Legal obligations of a vehicle or a driver (KB §6.1). Shown to the user as "documentos".
/// </summary>
public enum ObligationType
{
    Soat,
    TechnicalInspection,
    VehicleTax,
    CirculationTax,
    TrafficLights,
    LiabilityPolicies,
    OperationCard,
    PreventiveReview,
    UsefulLife,
    FireExtinguisher,
    DrivingLicence
}
