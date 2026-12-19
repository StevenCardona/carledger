using CarLedger.WebServices.Application.MaintenancePlans.Models;

namespace CarLedger.WebServices.Application.MaintenancePlans.UseCases.CreateMaintenancePlan;

public sealed class CreateMaintenancePlanOutput
{
    public required Guid PlanId { get; init; }

    public required Guid VehicleClassId { get; init; }

    public Guid? ModelId { get; init; }

    public required string Source { get; init; }

    public required int Version { get; init; }

    public required IReadOnlyList<MaintenanceSuggestionItem> Items { get; init; }
}
