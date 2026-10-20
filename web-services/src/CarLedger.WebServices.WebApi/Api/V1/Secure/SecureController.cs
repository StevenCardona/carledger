using System.Security.Claims;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.WebApi.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.Secure;

/// <summary>
/// Stub protected endpoint used to verify Clerk JWT validation (JWKS).
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/secure")]
public sealed class SecureController : ControllerBase
{
    /// <summary>Echoes the authenticated subject (<c>sub</c>) from the Clerk JWT.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public IActionResult Get()
    {
        var subject = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        var response = ApiResponse.From(
            new { sub = subject },
            Array.Empty<Message>(),
            StatusCodes.Status200OK);

        return Ok(response);
    }
}
