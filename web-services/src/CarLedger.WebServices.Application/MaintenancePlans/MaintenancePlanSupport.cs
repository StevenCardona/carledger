using CarLedger.WebServices.Application.MaintenancePlans.Models;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;

namespace CarLedger.WebServices.Application.MaintenancePlans;

/// <summary>Plan selection and concept mapping shared by the maintenance suggestion use cases (design B-09).</summary>
internal static class MaintenancePlanSupport
{
    /// <summary>Plan codes outside the seven expense concepts are tracked as general maintenance.</summary>
    public static string PendingConceptFor(string planConceptCode) =>
        ExpenseConceptCodes.IsValid(planConceptCode) && !ExpenseConceptCodes.IsFuel(planConceptCode)
            ? ExpenseConceptCodes.Normalize(planConceptCode)
            : ExpenseConceptCodes.MaintenanceGeneral;

    /// <summary>
    /// Plan for the vehicle's class; a plan for the vehicle's model replaces it. The highest version wins.
    /// </summary>
    public static async Task<MaintenancePlan?> FindForVehicleAsync(
        IReadOnlyRepository<MaintenancePlan> planReadRepository,
        Vehicle vehicle,
        CancellationToken cancellationToken)
    {
        var classId = vehicle.VehicleClassId;
        var modelId = vehicle.ModelId;
        var plans = await planReadRepository.ListAsync(
            plan => plan.VehicleClassId == classId && (plan.ModelId == null || plan.ModelId == modelId),
            cancellationToken);

        return plans
                .Where(plan => modelId is not null && plan.ModelId == modelId)
                .OrderByDescending(plan => plan.Version)
                .FirstOrDefault()
            ?? plans
                .Where(plan => plan.ModelId is null)
                .OrderByDescending(plan => plan.Version)
                .FirstOrDefault();
    }

    /// <summary>True when the plan applies to the vehicle (same class, class-wide or same model).</summary>
    public static bool Applies(MaintenancePlan plan, Vehicle vehicle) =>
        plan.VehicleClassId == vehicle.VehicleClassId
        && (plan.ModelId is null || plan.ModelId == vehicle.ModelId);

    /// <summary>True when an open pending item already covers the plan item.</summary>
    public static bool IsCovered(MaintenancePlanItem item, IEnumerable<PendingItem> pendingItems)
    {
        var mapped = PendingConceptFor(item.ConceptCode);
        return pendingItems.Any(pending =>
            pending.PlanItemId == item.Id
            || (mapped != ExpenseConceptCodes.MaintenanceGeneral && pending.ConceptCode == mapped)
            || (mapped == ExpenseConceptCodes.MaintenanceGeneral
                && pending.ConceptCode == ExpenseConceptCodes.MaintenanceGeneral
                && string.Equals(pending.Title, item.Label, StringComparison.OrdinalIgnoreCase)));
    }

    public static MaintenanceSuggestionItem ToSuggestion(MaintenancePlanItem item) =>
        new()
        {
            PlanItemId = item.Id,
            ConceptCode = item.ConceptCode,
            Label = item.Label,
            IntervalKm = item.IntervalKm,
            IntervalMonths = item.IntervalMonths,
            Notes = item.Notes
        };
}
