using CarLedger.WebServices.Application.Fleets.UseCases.CreateFleet;
using CarLedger.WebServices.Application.Fleets.UseCases.DeleteFleet;
using CarLedger.WebServices.Application.Fleets.UseCases.ListFleets;
using CarLedger.WebServices.Application.Fleets.UseCases.SetFleetVehicles;
using CarLedger.WebServices.Application.Fleets.UseCases.UpdateFleet;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.WebApi.Contracts;
using CarLedger.WebServices.WebApi.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.Fleets;

/// <summary>Vehicle fleets (design B-02).</summary>
[ApiController]
[Authorize]
[Route("api/v1/fleets")]
public sealed class FleetsController(
    IListFleetsUseCase listFleets,
    ICreateFleetUseCase createFleet,
    IUpdateFleetUseCase updateFleet,
    IDeleteFleetUseCase deleteFleet,
    ISetFleetVehiclesUseCase setFleetVehicles,
    IClerkIdentityResolver identityResolver) : ClerkApiController(identityResolver)
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await listFleets.ExecuteAsync(
            new ListFleetsInput { ClerkUserId = identity.ClerkUserId },
            cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(result.Data!.Items));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create(
        [FromBody] CreateFleetInput input,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        var result = await createFleet.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return CreatedResult(result.Data!.Fleet);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateFleetInput input,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.FleetId = id;
        var result = await updateFleet.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(result.Data!.Fleet));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await deleteFleet.ExecuteAsync(
            new DeleteFleetInput
            {
                ClerkUserId = identity.ClerkUserId,
                FleetId = id
            },
            cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(new { fleetId = result.Data!.FleetId }));
    }

    [HttpPut("{id:guid}/vehicles")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetVehicles(
        Guid id,
        [FromBody] SetFleetVehiclesInput input,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.FleetId = id;
        var result = await setFleetVehicles.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(result.Data!.Fleet));
    }
}
