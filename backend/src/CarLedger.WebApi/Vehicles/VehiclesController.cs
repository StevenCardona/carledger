using CarLedger.Application.Shared.Documents;
using CarLedger.Application.Shared.Paging;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Application.Vehicles.UseCases.CreateVehicle;
using CarLedger.Application.Vehicles.UseCases.GetVehicle;
using CarLedger.Application.Vehicles.UseCases.ListVehicles;
using CarLedger.Application.Vehicles.UseCases.UpdateVehicle;
using CarLedger.Models.Vehicles;
using CarLedger.Application.Vehicles.UseCases.ReadRegistrationCard;
using CarLedger.WebApi.Shared;
using CarLedger.WebApi.Shared.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CarLedger.WebApi.Vehicles;

/// <summary>
/// Creating a vehicle takes two calls: read the registration card, then send the form that must agree with it.
/// </summary>
[Route("api/vehicles")]
public class VehiclesController(
    ReadRegistrationCardUseCase readRegistrationCard,
    CreateVehicleUseCase createVehicle,
    ListVehiclesUseCase listVehicles,
    GetVehicleUseCase getVehicle,
    UpdateVehicleUseCase updateVehicle) : ApiController
{
    /// <summary>
    /// Two pictures of up to 5 MB plus the form overhead.
    /// </summary>
    private const long MaxUploadBytes = 12 * 1024 * 1024;

    [HttpPost("card-readings")]
    [EnableRateLimiting(RateLimiting.AiPolicy)]
    [RequestSizeLimit(MaxUploadBytes)]
    public async Task<IActionResult> ReadCard(
        [FromForm] IFormFile? front,
        [FromForm] IFormFile? back,
        CancellationToken cancellationToken)
    {
        UploadedFile? frontFile = await ReadFileAsync(front, cancellationToken);
        UploadedFile? backFile = await ReadFileAsync(back, cancellationToken);
        ReadRegistrationCardInput input = new(frontFile, backFile);

        Result<CardReadingOutput> result = await readRegistrationCard.ExecuteAsync(CurrentUserId, input, cancellationToken);

        return FromResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] VehicleStatus? status,
        [FromQuery] VehicleType? type,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        ListVehiclesInput input = new(status, type, page, pageSize);

        PagedOutput<VehicleListItemOutput> output = await listVehicles.ExecuteAsync(CurrentUserId, input, cancellationToken);

        return Ok(output);
    }

    [HttpGet("{vehicleId:guid}")]
    public async Task<IActionResult> Get(Guid vehicleId, CancellationToken cancellationToken)
    {
        Result<VehicleDetailOutput> result = await getVehicle.ExecuteAsync(CurrentUserId, vehicleId, cancellationToken);

        return FromResult(result);
    }

    [HttpPatch("{vehicleId:guid}")]
    public async Task<IActionResult> Update(Guid vehicleId, UpdateVehicleInput input, CancellationToken cancellationToken)
    {
        Result<VehicleDetailOutput> result = await updateVehicle.ExecuteAsync(CurrentUserId, vehicleId, input, cancellationToken);

        return FromResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateVehicleInput input, CancellationToken cancellationToken)
    {
        Result<VehicleCreatedOutput> result = await createVehicle.ExecuteAsync(CurrentUserId, input, cancellationToken);
        if (result.Error is not null)
        {
            return FromResult(result);
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    private static async Task<UploadedFile?> ReadFileAsync(IFormFile? formFile, CancellationToken cancellationToken)
    {
        if (formFile is null)
        {
            return null;
        }

        await using Stream stream = formFile.OpenReadStream();
        using MemoryStream buffer = new();
        await stream.CopyToAsync(buffer, cancellationToken);

        UploadedFile file = new(buffer.ToArray());

        return file;
    }
}
