using CarLedger.Application.Maintenance;
using CarLedger.Application.Maintenance.UseCases.GetMaintenancePlan;
using CarLedger.Application.Maintenance.UseCases.ListWorkshopComparisons;
using CarLedger.Application.Maintenance.UseCases.UpdateMaintenancePlanItem;
using CarLedger.Application.Shared.Results;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebApi.Maintenance;

/// <summary>
/// A vehicle's maintenance plan (what is left of each item) and the workshop comparison.
/// </summary>
[Route("api/vehicles/{vehicleId:guid}")]
public class MaintenancePlanController(
    GetMaintenancePlanUseCase getPlan,
    UpdateMaintenancePlanItemUseCase updatePlanItem,
    ListWorkshopComparisonsUseCase listComparisons) : ApiController
{
    [HttpGet("maintenance-plan")]
    public async Task<IActionResult> Get(Guid vehicleId, CancellationToken cancellationToken)
    {
        Result<MaintenancePlanOutput> result = await getPlan.ExecuteAsync(CurrentUserId, vehicleId, cancellationToken);

        return FromResult(result);
    }

    [HttpPut("maintenance-plan/{maintenanceTypeId:guid}")]
    public async Task<IActionResult> UpdateItem(
        Guid vehicleId,
        Guid maintenanceTypeId,
        UpdateMaintenancePlanItemInput input,
        CancellationToken cancellationToken)
    {
        Result<MaintenancePlanOutput> result = await updatePlanItem.ExecuteAsync(CurrentUserId, vehicleId, maintenanceTypeId, input, cancellationToken);

        return FromResult(result);
    }

    [HttpGet("workshop-comparisons")]
    public async Task<IActionResult> Comparisons(Guid vehicleId, CancellationToken cancellationToken)
    {
        Result<IReadOnlyList<WorkshopComparisonOutput>> result = await listComparisons.ExecuteAsync(CurrentUserId, vehicleId, cancellationToken);

        return FromResult(result);
    }
}
