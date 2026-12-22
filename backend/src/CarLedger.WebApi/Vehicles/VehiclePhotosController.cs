using CarLedger.Application.Shared.Documents;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Application.Vehicles.UseCases.AddVehiclePhoto;
using CarLedger.Application.Vehicles.UseCases.DeleteVehiclePhoto;
using CarLedger.Application.Vehicles.UseCases.GetVehiclePhotoFile;
using CarLedger.Application.Vehicles.UseCases.SetCoverPhoto;
using CarLedger.WebApi.Shared;
using CarLedger.WebApi.Shared.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CarLedger.WebApi.Vehicles;

/// <summary>
/// The photos of a vehicle: up to 5, one is the cover. Files are encrypted and only the owner downloads them.
/// </summary>
[Route("api/vehicles/{vehicleId:guid}/photos")]
public class VehiclePhotosController(
    AddVehiclePhotoUseCase addPhoto,
    SetCoverPhotoUseCase setCoverPhoto,
    DeleteVehiclePhotoUseCase deletePhoto,
    GetVehiclePhotoFileUseCase getPhotoFile) : ApiController
{
    /// <summary>
    /// One picture of up to 5 MB plus the form overhead.
    /// </summary>
    private const long MaxUploadBytes = 7 * 1024 * 1024;

    [HttpPost]
    [EnableRateLimiting(RateLimiting.UploadsPolicy)]
    [RequestSizeLimit(MaxUploadBytes)]
    public async Task<IActionResult> Add(Guid vehicleId, IFormFile? file, CancellationToken cancellationToken)
    {
        UploadedFile? uploadedFile = await UploadedFileReader.ReadAsync(file, cancellationToken);
        AddVehiclePhotoInput input = new(uploadedFile);

        Result<VehiclePhotoOutput> result = await addPhoto.ExecuteAsync(CurrentUserId, vehicleId, input, cancellationToken);
        if (result.Error is not null)
        {
            return FromResult(result);
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpPut("{photoId:guid}/cover")]
    public async Task<IActionResult> SetCover(Guid vehicleId, Guid photoId, CancellationToken cancellationToken)
    {
        Result result = await setCoverPhoto.ExecuteAsync(CurrentUserId, vehicleId, photoId, cancellationToken);

        return FromResult(result);
    }

    [HttpDelete("{photoId:guid}")]
    public async Task<IActionResult> Delete(Guid vehicleId, Guid photoId, CancellationToken cancellationToken)
    {
        Result result = await deletePhoto.ExecuteAsync(CurrentUserId, vehicleId, photoId, cancellationToken);

        return FromResult(result);
    }

    [HttpGet("{photoId:guid}")]
    public async Task<IActionResult> Get(Guid vehicleId, Guid photoId, CancellationToken cancellationToken)
    {
        Result<DocumentFileOutput> result = await getPhotoFile.ExecuteAsync(CurrentUserId, vehicleId, photoId, cancellationToken);
        if (result.Error is not null)
        {
            return FromResult(result);
        }

        Response.Headers.CacheControl = "private, no-store";

        return File(result.Value!.Content, result.Value.ContentType);
    }
}
