using CarLedger.WebServices.Application.MaintenancePlans.UseCases.AcceptMaintenanceSuggestion;
using CarLedger.WebServices.Application.MaintenancePlans.UseCases.ListMaintenanceSuggestions;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.WebApi.Contracts;
using CarLedger.WebServices.WebApi.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.MaintenancePlans;

/// <summary>JWT vehicle suggestions for maintenance plans (design B-09).</summary>
[ApiController]
[Authorize]
[Route("api/v1")]
public sealed class MaintenancePlansController(
    IListMaintenanceSuggestionsUseCase listSuggestions,
    IAcceptMaintenanceSuggestionUseCase acceptSuggestion,
    IClerkIdentityResolver identityResolver) : ClerkApiController(identityResolver)
{
    [HttpGet("vehicles/{vehicleId:guid}/maintenance-suggestions")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListSuggestions(Guid vehicleId, CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await listSuggestions.ExecuteAsync(
            new ListMaintenanceSuggestionsInput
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

    [HttpPost("vehicles/{vehicleId:guid}/maintenance-suggestions/{planItemId:guid}/accept")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AcceptSuggestion(
        Guid vehicleId,
        Guid planItemId,
        [FromBody] AcceptMaintenanceSuggestionInput? input,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        input ??= new AcceptMaintenanceSuggestionInput();
        input.ClerkUserId = identity.ClerkUserId;
        input.VehicleId = vehicleId;
        input.PlanItemId = planItemId;
        var result = await acceptSuggestion.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return CreatedResult(result.Data!.PendingItem);
    }
}
