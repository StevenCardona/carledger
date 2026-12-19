using CarLedger.WebServices.Application.Reference.UseCases.ListReferenceRules;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.WebApi.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.Reference;

/// <summary>Authenticated read of approved regulatory rules (F1-01).</summary>
[ApiController]
[Authorize]
[Route("api/v1/reference")]
public sealed class ReferenceRulesController(IListReferenceRulesUseCase listRules) : ControllerBase
{
    /// <summary>Lists approved rules filtered by type, city, class, and as-of date.</summary>
    [HttpGet("rules")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetRules(
        [FromQuery] string? type,
        [FromQuery] Guid? cityId,
        [FromQuery] Guid? vehicleClassId,
        [FromQuery] DateOnly? asOf,
        CancellationToken cancellationToken)
    {
        var result = await listRules.ExecuteAsync(
            new ListReferenceRulesInput
            {
                Type = type,
                CityId = cityId,
                VehicleClassId = vehicleClassId,
                AsOf = asOf
            },
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(result.Data!.Items));
    }
}
