using CarLedger.WebServices.Application.Policies.UseCases.CreatePolicy;
using CarLedger.WebServices.Application.Policies.UseCases.DeletePolicy;
using CarLedger.WebServices.Application.Policies.UseCases.ListVehiclePolicies;
using CarLedger.WebServices.Application.Policies.UseCases.UpdatePolicy;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.WebApi.Contracts;
using CarLedger.WebServices.WebApi.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.Policies;

/// <summary>Insurance policies per vehicle (design B-05).</summary>
[ApiController]
[Authorize]
[Route("api/v1")]
public sealed class PoliciesController(
    IListVehiclePoliciesUseCase listPolicies,
    ICreatePolicyUseCase createPolicy,
    IUpdatePolicyUseCase updatePolicy,
    IDeletePolicyUseCase deletePolicy,
    IClerkIdentityResolver identityResolver) : ClerkApiController(identityResolver)
{
    /// <summary>Lists the policies of a vehicle with the amount already paid.</summary>
    [HttpGet("vehicles/{vehicleId:guid}/policies")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> List(Guid vehicleId, CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await listPolicies.ExecuteAsync(
            new ListVehiclePoliciesInput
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

    /// <summary>Creates a policy and its renewal pending item.</summary>
    [HttpPost("vehicles/{vehicleId:guid}/policies")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create(
        Guid vehicleId,
        [FromBody] CreatePolicyInput input,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.VehicleId = vehicleId;
        var result = await createPolicy.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return CreatedResult(result.Data!.Policy);
    }

    [HttpPut("policies/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdatePolicyInput input,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.PolicyId = id;
        var result = await updatePolicy.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(Result<object>.Success(result.Data!.Policy));
    }

    [HttpDelete("policies/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await deletePolicy.ExecuteAsync(
            new DeletePolicyInput
            {
                ClerkUserId = identity.ClerkUserId,
                PolicyId = id
            },
            cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(new { policyId = result.Data!.PolicyId }));
    }
}