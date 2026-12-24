using CarLedger.Models.Legal;

namespace CarLedger.Application.Legal;

/// <summary>
/// The expense concept (KB §7.2) a document payment is saved under. Null: the document is not paid here
/// (useful life is a date, preventive review is recorded with maintenance).
/// </summary>
public static class ObligationExpenseConcept
{
    public static string? CodeFor(ObligationType obligation)
    {
        string? code = obligation switch
        {
            ObligationType.Soat => "soat",
            ObligationType.TechnicalInspection => "technical_inspection",
            ObligationType.VehicleTax => "vehicle_tax",
            ObligationType.CirculationTax => "circulation_tax",
            ObligationType.TrafficLights => "traffic_lights",
            ObligationType.LiabilityPolicies => "liability_policies",
            ObligationType.OperationCard => "operation_card",
            _ => null
        };

        return code;
    }
}
