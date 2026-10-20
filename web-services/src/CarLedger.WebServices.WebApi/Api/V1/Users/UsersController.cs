using CarLedger.WebServices.Application.Users.UseCases.GetCurrentUser;
using CarLedger.WebServices.Application.Users.UseCases.UpdateCurrentUser;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.WebApi.Contracts;
using CarLedger.WebServices.WebApi.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.Users;

/// <summary>Domain profile for the authenticated Clerk subject.</summary>
[ApiController]
[Authorize]
[Route("api/v1/users")]
public sealed class UsersController(
    IGetCurrentUserUseCase getCurrentUser,
    IUpdateCurrentUserUseCase updateCurrentUser,
    IClerkIdentityResolver identityResolver) : ControllerBase
{
    /// <summary>Returns the domain profile, creating it JIT when missing.</summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMe(CancellationToken cancellationToken)
    {
        var identity = identityResolver.Resolve(User);
        if (identity is null)
        {
            return UnauthorizedResult();
        }

        var result = await getCurrentUser.ExecuteAsync(
            new GetCurrentUserInput
            {
                ClerkUserId = identity.ClerkUserId,
                Email = identity.Email,
                DisplayName = identity.DisplayName
            },
            cancellationToken);

        return ResultHttpMapper.ToActionResult(result);
    }

    /// <summary>Completes onboarding fields (city, phone, consent).</summary>
    [HttpPut("me")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> PutMe(
        [FromBody] UpdateCurrentUserInput input,
        CancellationToken cancellationToken)
    {
        var identity = identityResolver.Resolve(User);
        if (identity is null)
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.Email = identity.Email;
        input.DisplayName = identity.DisplayName;

        var result = await updateCurrentUser.ExecuteAsync(input, cancellationToken);
        return ResultHttpMapper.ToActionResult(result);
    }

    private static IActionResult UnauthorizedResult() =>
        ResultHttpMapper.ToActionResult(
            Result<object>.Failure(
                ResultStatus.Unauthorized,
                new Message("UNAUTHORIZED", "Authentication is required.")));
}
