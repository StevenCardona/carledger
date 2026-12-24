using CarLedger.Application.Maintenance;
using CarLedger.Application.Maintenance.UseCases.CreateMaintenanceRecord;
using CarLedger.Application.Maintenance.UseCases.DeleteMaintenanceRecord;
using CarLedger.Application.Maintenance.UseCases.UpdateMaintenanceRecord;
using CarLedger.Application.Shared.Results;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebApi.Maintenance;

/// <summary>
/// Maintenance records of a vehicle. They are listed in the vehicle's history; the receipt goes through the receipts
/// routes.
/// </summary>
[Route("api/vehicles/{vehicleId:guid}/maintenance")]
public class MaintenanceRecordsController(
    CreateMaintenanceRecordUseCase createRecord,
    UpdateMaintenanceRecordUseCase updateRecord,
    DeleteMaintenanceRecordUseCase deleteRecord) : ApiController
{
    [HttpPost]
    public async Task<IActionResult> Create(Guid vehicleId, CreateMaintenanceRecordInput input, CancellationToken cancellationToken)
    {
        Result<MaintenanceRecordOutput> result = await createRecord.ExecuteAsync(CurrentUserId, vehicleId, input, cancellationToken);
        if (result.Error is not null)
        {
            return FromResult(result);
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpPut("{recordId:guid}")]
    public async Task<IActionResult> Update(Guid vehicleId, Guid recordId, UpdateMaintenanceRecordInput input, CancellationToken cancellationToken)
    {
        Result<MaintenanceRecordOutput> result = await updateRecord.ExecuteAsync(CurrentUserId, vehicleId, recordId, input, cancellationToken);

        return FromResult(result);
    }

    [HttpDelete("{recordId:guid}")]
    public async Task<IActionResult> Delete(Guid vehicleId, Guid recordId, CancellationToken cancellationToken)
    {
        Result result = await deleteRecord.ExecuteAsync(CurrentUserId, vehicleId, recordId, cancellationToken);

        return FromResult(result);
    }
}
