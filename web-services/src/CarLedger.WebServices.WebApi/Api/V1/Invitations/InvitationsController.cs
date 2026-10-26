using CarLedger.WebServices.Application.Vehicles.UseCases.AcceptMemberInvitation;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.WebApi.Contracts;
using CarLedger.WebServices.WebApi.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.Invitations;

/// <summary>Accept vehicle member invitations by raw token (design B-01).</summary>
[ApiController]
[Authorize]
[Route("api/v1/invitations")]
public sealed class InvitationsController(
    IAcceptMemberInvitationUseCase acceptMemberInvitation,
    IClerkIdentityResolver identityResolver) : ClerkApiController(identityResolver)
{
    /// <summary>Accepts a pending invitation. Token is single-use and expires in 7 days.</summary>
    [HttpPost("{token}/accept")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Accept(string token, CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await acceptMemberInvitation.ExecuteAsync(
            new AcceptMemberInvitationInput
            {
                ClerkUserId = identity.ClerkUserId,
                Token = token
            },
            cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(result.Data!.Member));
    }
}
