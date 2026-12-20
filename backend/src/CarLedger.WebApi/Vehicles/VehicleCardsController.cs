using CarLedger.Application.Shared.Documents;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Application.Vehicles.UseCases.GetVehicleDocumentFile;
using CarLedger.Application.Vehicles.UseCases.ListVehicleDocuments;
using CarLedger.Application.Vehicles.UseCases.ReplaceRegistrationCard;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebApi.Vehicles;

/// <summary>
/// The registration cards of a vehicle: a new card (read first with <c>POST /api/vehicles/card-readings</c>) and the
/// history of the previous ones. Files are encrypted and only the owner downloads them.
/// </summary>
[Route("api/vehicles/{vehicleId:guid}")]
public class VehicleCardsController(
    ReplaceRegistrationCardUseCase replaceCard,
    ListVehicleDocumentsUseCase listDocuments,
    GetVehicleDocumentFileUseCase getDocumentFile) : ApiController
{
    [HttpPost("card")]
    public async Task<IActionResult> Replace(Guid vehicleId, ReplaceRegistrationCardInput input, CancellationToken cancellationToken)
    {
        Result<VehicleDetailOutput> result = await replaceCard.ExecuteAsync(CurrentUserId, vehicleId, input, cancellationToken);

        return FromResult(result);
    }

    [HttpGet("documents")]
    public async Task<IActionResult> List(Guid vehicleId, CancellationToken cancellationToken)
    {
        Result<IReadOnlyList<VehicleDocumentOutput>> result = await listDocuments.ExecuteAsync(CurrentUserId, vehicleId, cancellationToken);

        return FromResult(result);
    }

    [HttpGet("documents/{documentId:guid}/front")]
    public async Task<IActionResult> GetFront(Guid vehicleId, Guid documentId, CancellationToken cancellationToken)
    {
        IActionResult response = await GetFileAsync(vehicleId, documentId, DocumentSide.Front, cancellationToken);

        return response;
    }

    [HttpGet("documents/{documentId:guid}/back")]
    public async Task<IActionResult> GetBack(Guid vehicleId, Guid documentId, CancellationToken cancellationToken)
    {
        IActionResult response = await GetFileAsync(vehicleId, documentId, DocumentSide.Back, cancellationToken);

        return response;
    }

    private async Task<IActionResult> GetFileAsync(Guid vehicleId, Guid documentId, DocumentSide side, CancellationToken cancellationToken)
    {
        Result<DocumentFileOutput> result = await getDocumentFile.ExecuteAsync(CurrentUserId, vehicleId, documentId, side, cancellationToken);
        if (result.Error is not null)
        {
            return FromResult(result);
        }

        Response.Headers.CacheControl = "private, no-store";

        return File(result.Value!.Content, result.Value.ContentType);
    }
}
