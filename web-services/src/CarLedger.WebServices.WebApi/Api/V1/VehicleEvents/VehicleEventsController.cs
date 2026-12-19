using CarLedger.WebServices.Application.VehicleEvents.UseCases.CreateVehicleEvent;
using CarLedger.WebServices.Application.VehicleEvents.UseCases.DeleteVehicleEvent;
using CarLedger.WebServices.Application.VehicleEvents.UseCases.ListVehicleEvents;
using CarLedger.WebServices.Application.VehicleEvents.UseCases.UpdateVehicleEvent;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.WebApi.Contracts;
using CarLedger.WebServices.WebApi.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.VehicleEvents;

/// <summary>Important events in the history of a vehicle (design B-06).</summary>
[ApiController]
[Authorize]
[Route("api/v1")]
public sealed class VehicleEventsController(
    IListVehicleEventsUseCase listEvents,
    ICreateVehicleEventUseCase createEvent,
    IUpdateVehicleEventUseCase updateEvent,
    IDeleteVehicleEventUseCase deleteEvent,
    IClerkIdentityResolver identityResolver) : ClerkApiController(identityResolver)
{
    [HttpGet("vehicles/{vehicleId:guid}/events")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> List(Guid vehicleId, CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await listEvents.ExecuteAsync(
            new ListVehicleEventsInput
            {
                ClerkUserId = identity.ClerkUserId,
                VehicleId = vehicleId
            },
            cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(Result<object>.Success(result.Data!.Items));
    }

    [HttpPost("vehicles/{vehicleId:guid}/events")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create(
        Guid vehicleId,
        [FromBody] CreateVehicleEventInput input,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.VehicleId = vehicleId;
        var result = await createEvent.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return CreatedResult(result.Data!.Event);
    }

    [HttpPut("events/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateVehicleEventInput input,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.EventId = id;
        var result = await updateEvent.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(Result<object>.Success(result.Data!.Event));
    }

    [HttpDelete("events/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await deleteEvent.ExecuteAsync(
            new DeleteVehicleEventInput
            {
                ClerkUserId = identity.ClerkUserId,
                EventId = id
            },
            cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(new { eventId = result.Data!.EventId }));
    }
}