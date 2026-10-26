using CarLedger.WebServices.Application.IncomeSchedules.UseCases.CreateIncomeSchedule;
using CarLedger.WebServices.Application.IncomeSchedules.UseCases.DeleteIncomeSchedule;
using CarLedger.WebServices.Application.IncomeSchedules.UseCases.ListVehicleIncomeSchedules;
using CarLedger.WebServices.Application.IncomeSchedules.UseCases.UpdateIncomeSchedule;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.WebApi.Contracts;
using CarLedger.WebServices.WebApi.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.IncomeSchedules;

/// <summary>Recurring incomes per vehicle (design B-07).</summary>
[ApiController]
[Authorize]
[Route("api/v1")]
public sealed class IncomeSchedulesController(
    IListVehicleIncomeSchedulesUseCase listSchedules,
    ICreateIncomeScheduleUseCase createSchedule,
    IUpdateIncomeScheduleUseCase updateSchedule,
    IDeleteIncomeScheduleUseCase deleteSchedule,
    IClerkIdentityResolver identityResolver) : ClerkApiController(identityResolver)
{
    [HttpGet("vehicles/{vehicleId:guid}/income-schedules")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> List(Guid vehicleId, CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await listSchedules.ExecuteAsync(
            new ListVehicleIncomeSchedulesInput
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

    [HttpPost("vehicles/{vehicleId:guid}/income-schedules")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create(
        Guid vehicleId,
        [FromBody] CreateIncomeScheduleInput input,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.VehicleId = vehicleId;
        var result = await createSchedule.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return CreatedResult(result.Data!.Schedule);
    }

    /// <summary>Updates a schedule; send <c>status: "stopped"</c> to stop generating incomes.</summary>
    [HttpPut("income-schedules/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateIncomeScheduleInput input,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.ScheduleId = id;
        var result = await updateSchedule.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(Result<object>.Success(result.Data!.Schedule));
    }

    [HttpDelete("income-schedules/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await deleteSchedule.ExecuteAsync(
            new DeleteIncomeScheduleInput
            {
                ClerkUserId = identity.ClerkUserId,
                ScheduleId = id
            },
            cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(new { scheduleId = result.Data!.ScheduleId }));
    }
}