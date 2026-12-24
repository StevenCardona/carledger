using CarLedger.Application.People;
using CarLedger.Application.People.UseCases.AssignPerson;
using CarLedger.Application.People.UseCases.EndAssignment;
using CarLedger.Application.People.UseCases.ListVehicleAssignments;
using CarLedger.Application.Shared.Results;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebApi.People;

/// <summary>
/// Who drives or helps in each vehicle, with history. Moving someone = end one assignment and start another.
/// </summary>
[Route("api")]
public class AssignmentsController(
    AssignPersonUseCase assignPerson,
    EndAssignmentUseCase endAssignment,
    ListVehicleAssignmentsUseCase listAssignments) : ApiController
{
    /// <summary>
    /// Assigns a person to the vehicle; the answer carries warnings that never block.
    /// </summary>
    [HttpPost("vehicles/{vehicleId:guid}/assignments")]
    public async Task<IActionResult> Assign(Guid vehicleId, AssignPersonInput input, CancellationToken cancellationToken)
    {
        Result<AssignmentOutput> result = await assignPerson.ExecuteAsync(CurrentUserId, vehicleId, input, cancellationToken);
        if (result.Error is not null)
        {
            return FromResult(result);
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    /// <summary>
    /// Current assignments of the vehicle (with warnings) and the ended ones.
    /// </summary>
    [HttpGet("vehicles/{vehicleId:guid}/assignments")]
    public async Task<IActionResult> List(Guid vehicleId, CancellationToken cancellationToken)
    {
        Result<VehicleAssignmentsOutput> result = await listAssignments.ExecuteAsync(CurrentUserId, vehicleId, cancellationToken);

        return FromResult(result);
    }

    /// <summary>
    /// Ends an assignment (default today); it stays in the history.
    /// </summary>
    [HttpPost("assignments/{assignmentId:guid}/end")]
    public async Task<IActionResult> End(Guid assignmentId, EndAssignmentInput input, CancellationToken cancellationToken)
    {
        Result<AssignmentOutput> result = await endAssignment.ExecuteAsync(CurrentUserId, assignmentId, input, cancellationToken);

        return FromResult(result);
    }
}
