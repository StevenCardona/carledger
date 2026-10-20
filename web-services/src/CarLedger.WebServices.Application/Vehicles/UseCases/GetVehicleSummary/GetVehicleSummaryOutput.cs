using CarLedger.WebServices.Application.Vehicles.Summary;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicleSummary;

public sealed class GetVehicleSummaryOutput
{
    public required VehiclePeriodSummary Summary { get; init; }
}
