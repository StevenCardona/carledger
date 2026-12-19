using CarLedger.WebServices.Application.PendingItems.UseCases.CompletePendingItem;
using CarLedger.WebServices.Application.PendingItems.UseCases.DeletePendingItem;
using CarLedger.WebServices.Application.PendingItems.UseCases.ListUpcomingPendingItems;
using CarLedger.WebServices.Application.PendingItems.UseCases.UpdatePendingItem;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.WebApi.Contracts;
using CarLedger.WebServices.WebApi.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.PendingItems;

/// <summary>Pending items across vehicles: upcoming list, edit, delete and complete (design UX-05/06).</summary>
[ApiController]
[Authorize]
[Route("api/v1/pending-items")]
public sealed class PendingItemsController(
    IListUpcomingPendingItemsUseCase listUpcoming,
    IUpdatePendingItemUseCase updatePendingItem,
    IDeletePendingItemUseCase deletePendingItem,
    ICompletePendingItemUseCase completePendingItem,
    IClerkIdentityResolver identityResolver) : ClerkApiController(identityResolver)
{
    /// <summary>Most urgent pending items for the caller, optionally for one vehicle.</summary>
    /// <param name="vehicleId">Optional vehicle scope.</param>
    /// <param name="limit">Default 3, max 50.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    [HttpGet("upcoming")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Upcoming(
        [FromQuery] Guid? vehicleId,
        [FromQuery] int? limit,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await listUpcoming.ExecuteAsync(
            new ListUpcomingPendingItemsInput
            {
                ClerkUserId = identity.ClerkUserId,
                VehicleId = vehicleId,
                Limit = limit
            },
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(result.Data!.Items));
    }

    /// <summary>Updates a pending item that is not done yet.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdatePendingItemInput input,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.PendingItemId = id;
        var result = await updatePendingItem.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(result.Data!.PendingItem));
    }

    /// <summary>Soft-deletes a pending item.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await deletePendingItem.ExecuteAsync(
            new DeletePendingItemInput
            {
                ClerkUserId = identity.ClerkUserId,
                PendingItemId = id
            },
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(Result<object>.Success());
    }

    /// <summary>
    /// Marks a pending item done. With an amount it also creates the expense, and with repeat fields
    /// it creates the next pending item.
    /// </summary>
    [HttpPost("{id:guid}/complete")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Complete(
        Guid id,
        [FromBody] CompletePendingItemInput input,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.PendingItemId = id;
        var result = await completePendingItem.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(Result<object>.Success(result.Data!));
    }
}