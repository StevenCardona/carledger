using CarLedger.WebServices.Application.Reminders.UseCases.UpdateReminder;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.WebApi.Contracts;
using CarLedger.WebServices.WebApi.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.Reminders;

/// <summary>Reminder update by id (ownership via the parent vehicle).</summary>
[ApiController]
[Authorize]
[Route("api/v1/reminders")]
public sealed class RemindersController(
    IUpdateReminderUseCase updateReminder,
    IClerkIdentityResolver identityResolver) : ControllerBase
{
    /// <summary>Updates a reminder owned by the caller.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateReminderInput input,
        CancellationToken cancellationToken)
    {
        var identity = identityResolver.Resolve(User);
        if (identity is null)
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.ReminderId = id;
        var result = await updateReminder.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(result.Data!.Reminder));
    }

    private static IActionResult UnauthorizedResult() =>
        ResultHttpMapper.ToActionResult(
            Result<object>.Failure(
                ResultStatus.Unauthorized,
                new Message("UNAUTHORIZED", "Authentication is required.")));
}
