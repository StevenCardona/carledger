using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.WebApi.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.Health;

/// <summary>
/// Anonymous health probe for load balancers and local smoke tests.
/// </summary>
[ApiController]
[Route("api/v1/health")]
public sealed class HealthController : ControllerBase
{
    /// <summary>Returns a standard API envelope with status ok.</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        var response = ApiResponse.From(
            new { status = "ok" },
            Array.Empty<Message>(),
            StatusCodes.Status200OK);

        return Ok(response);
    }
}
