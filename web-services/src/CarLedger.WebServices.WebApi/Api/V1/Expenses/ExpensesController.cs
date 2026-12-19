using CarLedger.WebServices.Application.Expenses.UseCases.DeleteExpense;
using CarLedger.WebServices.Application.Expenses.UseCases.UpdateExpense;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.WebApi.Contracts;
using CarLedger.WebServices.WebApi.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.Expenses;

/// <summary>Expense update and soft delete by id (ownership via the parent vehicle).</summary>
[ApiController]
[Authorize]
[Route("api/v1/expenses")]
public sealed class ExpensesController(
    IUpdateExpenseUseCase updateExpense,
    IDeleteExpenseUseCase deleteExpense,
    IClerkIdentityResolver identityResolver) : ControllerBase
{
    /// <summary>Updates an expense owned by the caller.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateExpenseInput input,
        CancellationToken cancellationToken)
    {
        var identity = identityResolver.Resolve(User);
        if (identity is null)
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.ExpenseId = id;
        var result = await updateExpense.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(result.Data!.Expense));
    }

    /// <summary>Soft-deletes an expense owned by the caller.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var identity = identityResolver.Resolve(User);
        if (identity is null)
        {
            return UnauthorizedResult();
        }

        var result = await deleteExpense.ExecuteAsync(
            new DeleteExpenseInput
            {
                ClerkUserId = identity.ClerkUserId,
                ExpenseId = id
            },
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(Result<object>.Success());
    }

    private static IActionResult UnauthorizedResult() =>
        ResultHttpMapper.ToActionResult(
            Result<object>.Failure(
                ResultStatus.Unauthorized,
                new Message("UNAUTHORIZED", "Authentication is required.")));
}
