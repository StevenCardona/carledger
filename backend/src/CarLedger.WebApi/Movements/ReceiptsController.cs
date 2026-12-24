using CarLedger.Application.Movements;
using CarLedger.Application.Movements.UseCases.GetReceiptFile;
using CarLedger.Application.Movements.UseCases.UploadReceipt;
using CarLedger.Application.Shared.Documents;
using CarLedger.Application.Shared.Results;
using CarLedger.Models.Legal;
using CarLedger.WebApi.Shared;
using CarLedger.WebApi.Shared.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CarLedger.WebApi.Movements;

/// <summary>
/// The receipt of a fuel log or expense: one per movement, a new one replaces it.
/// </summary>
[Route("api/vehicles/{vehicleId:guid}")]
public class ReceiptsController(
    UploadReceiptUseCase uploadReceipt,
    GetReceiptFileUseCase getReceiptFile) : ApiController
{
    /// <summary>
    /// One file of up to 5 MB plus the form overhead.
    /// </summary>
    private const long MaxUploadBytes = 7 * 1024 * 1024;

    [HttpPost("fuel-logs/{fuelLogId:guid}/receipt")]
    [EnableRateLimiting(RateLimiting.UploadsPolicy)]
    [RequestSizeLimit(MaxUploadBytes)]
    public async Task<IActionResult> UploadFuelLogReceipt(Guid vehicleId, Guid fuelLogId, IFormFile? file, CancellationToken cancellationToken)
    {
        IActionResult response = await UploadAsync(vehicleId, AttachmentOwnerType.FuelLog, fuelLogId, file, cancellationToken);

        return response;
    }

    [HttpGet("fuel-logs/{fuelLogId:guid}/receipt")]
    public async Task<IActionResult> GetFuelLogReceipt(Guid vehicleId, Guid fuelLogId, CancellationToken cancellationToken)
    {
        IActionResult response = await GetAsync(vehicleId, AttachmentOwnerType.FuelLog, fuelLogId, cancellationToken);

        return response;
    }

    [HttpPost("expenses/{expenseId:guid}/receipt")]
    [EnableRateLimiting(RateLimiting.UploadsPolicy)]
    [RequestSizeLimit(MaxUploadBytes)]
    public async Task<IActionResult> UploadExpenseReceipt(Guid vehicleId, Guid expenseId, IFormFile? file, CancellationToken cancellationToken)
    {
        IActionResult response = await UploadAsync(vehicleId, AttachmentOwnerType.Expense, expenseId, file, cancellationToken);

        return response;
    }

    [HttpGet("expenses/{expenseId:guid}/receipt")]
    public async Task<IActionResult> GetExpenseReceipt(Guid vehicleId, Guid expenseId, CancellationToken cancellationToken)
    {
        IActionResult response = await GetAsync(vehicleId, AttachmentOwnerType.Expense, expenseId, cancellationToken);

        return response;
    }

    [HttpPost("maintenance/{recordId:guid}/receipt")]
    [EnableRateLimiting(RateLimiting.UploadsPolicy)]
    [RequestSizeLimit(MaxUploadBytes)]
    public async Task<IActionResult> UploadMaintenanceReceipt(Guid vehicleId, Guid recordId, IFormFile? file, CancellationToken cancellationToken)
    {
        IActionResult response = await UploadAsync(vehicleId, AttachmentOwnerType.MaintenanceRecord, recordId, file, cancellationToken);

        return response;
    }

    [HttpGet("maintenance/{recordId:guid}/receipt")]
    public async Task<IActionResult> GetMaintenanceReceipt(Guid vehicleId, Guid recordId, CancellationToken cancellationToken)
    {
        IActionResult response = await GetAsync(vehicleId, AttachmentOwnerType.MaintenanceRecord, recordId, cancellationToken);

        return response;
    }

    private async Task<IActionResult> UploadAsync(
        Guid vehicleId,
        AttachmentOwnerType ownerType,
        Guid ownerId,
        IFormFile? file,
        CancellationToken cancellationToken)
    {
        UploadedFile? uploadedFile = await UploadedFileReader.ReadAsync(file, cancellationToken);
        Result<ReceiptOutput> result = await uploadReceipt.ExecuteAsync(CurrentUserId, vehicleId, ownerType, ownerId, uploadedFile, cancellationToken);
        if (result.Error is not null)
        {
            return FromResult(result);
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    private async Task<IActionResult> GetAsync(Guid vehicleId, AttachmentOwnerType ownerType, Guid ownerId, CancellationToken cancellationToken)
    {
        Result<DocumentFileOutput> result = await getReceiptFile.ExecuteAsync(CurrentUserId, vehicleId, ownerType, ownerId, cancellationToken);
        if (result.Error is not null)
        {
            return FromResult(result);
        }

        Response.Headers.CacheControl = "private, no-store";

        return File(result.Value!.Content, result.Value.ContentType);
    }
}
