using CarLedger.WebServices.Application.Attachments.UseCases.ListVehicleAttachments;
using CarLedger.WebServices.Application.Expenses.UseCases.CreateExpense;
using CarLedger.WebServices.Application.Expenses.UseCases.ListVehicleExpenses;
using CarLedger.WebServices.Application.FuelLogs.UseCases.CreateFuelLog;
using CarLedger.WebServices.Application.FuelLogs.UseCases.ListVehicleFuelLogs;
using CarLedger.WebServices.Application.Incomes.UseCases.CreateIncome;
using CarLedger.WebServices.Application.Incomes.UseCases.ListVehicleIncomes;
using CarLedger.WebServices.Application.PendingItems.UseCases.CreatePendingItem;
using CarLedger.WebServices.Application.PendingItems.UseCases.ListVehiclePendingItems;
using CarLedger.WebServices.Application.Vehicles.UseCases.ChangeVehicleActivity;
using CarLedger.WebServices.Application.Vehicles.UseCases.CreateMemberInvitation;
using CarLedger.WebServices.Application.Vehicles.UseCases.CreateVehicle;
using CarLedger.WebServices.Application.Vehicles.UseCases.DeleteVehicle;
using CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicle;
using CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicleAnnualCost;
using CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicleSummary;
using CarLedger.WebServices.Application.Vehicles.UseCases.ListVehicleActivities;
using CarLedger.WebServices.Application.Vehicles.UseCases.ListVehicleMembers;
using CarLedger.WebServices.Application.Vehicles.UseCases.ListVehicles;
using CarLedger.WebServices.Application.Vehicles.UseCases.RevokeVehicleMember;
using CarLedger.WebServices.Application.Vehicles.UseCases.UpdateVehicle;
using CarLedger.WebServices.Application.Vehicles.UseCases.UpdateVehicleMember;
using CarLedger.WebServices.Application.Vehicles.UseCases.DismissVehicleProfileCard;
using CarLedger.WebServices.Application.Vehicles.UseCases.UpdateVehicleOdometer;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.WebApi.Contracts;
using CarLedger.WebServices.WebApi.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.Vehicles;

/// <summary>Vehicle CRUD and activity history for the authenticated owner.</summary>
[ApiController]
[Authorize]
[Route("api/v1/vehicles")]
public sealed class VehiclesController(
    IListVehiclesUseCase listVehicles,
    ICreateVehicleUseCase createVehicle,
    IGetVehicleUseCase getVehicle,
    IGetVehicleSummaryUseCase getVehicleSummary,
    IGetVehicleAnnualCostUseCase getVehicleAnnualCost,
    IUpdateVehicleUseCase updateVehicle,
    IDeleteVehicleUseCase deleteVehicle,
    IListVehicleActivitiesUseCase listVehicleActivities,
    IChangeVehicleActivityUseCase changeVehicleActivity,
    IListVehicleExpensesUseCase listVehicleExpenses,
    ICreateExpenseUseCase createExpense,
    IListVehicleFuelLogsUseCase listVehicleFuelLogs,
    ICreateFuelLogUseCase createFuelLog,
    IListVehicleIncomesUseCase listVehicleIncomes,
    ICreateIncomeUseCase createIncome,
    IListVehiclePendingItemsUseCase listVehiclePendingItems,
    ICreatePendingItemUseCase createPendingItem,
    IUpdateVehicleOdometerUseCase updateVehicleOdometer,
    IDismissVehicleProfileCardUseCase dismissVehicleProfileCard,
    IListVehicleAttachmentsUseCase listVehicleAttachments,
    IListVehicleMembersUseCase listVehicleMembers,
    ICreateMemberInvitationUseCase createMemberInvitation,
    IUpdateVehicleMemberUseCase updateVehicleMember,
    IRevokeVehicleMemberUseCase revokeVehicleMember,
    IClerkIdentityResolver identityResolver) : ClerkApiController(identityResolver)
{
    /// <summary>Lists active vehicles owned by the caller, with current-month summary.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await listVehicles.ExecuteAsync(
            new ListVehiclesInput { ClerkUserId = identity.ClerkUserId },
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(result.Data!.Items));
    }

    /// <summary>Creates a vehicle with active ownership and initial activity.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreateVehicleInput input,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        var result = await createVehicle.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return CreatedResult(result.Data!.Vehicle);
    }

    /// <summary>Returns vehicle detail when the caller is the active owner.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await getVehicle.ExecuteAsync(
            new GetVehicleInput
            {
                ClerkUserId = identity.ClerkUserId,
                VehicleId = id
            },
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(result.Data!.Vehicle));
    }

    /// <summary>
    /// Returns deterministic period summary (profit, cost/km, fuel consumption) from PostgreSQL.
    /// </summary>
    [HttpGet("{id:guid}/summary")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSummary(
        Guid id,
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await getVehicleSummary.ExecuteAsync(
            new GetVehicleSummaryInput
            {
                ClerkUserId = identity.ClerkUserId,
                VehicleId = id,
                From = from,
                To = to
            },
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(result.Data!.Summary));
    }

    /// <summary>Annual cost estimate and monthly reserve (design B-08).</summary>
    [HttpGet("{id:guid}/annual-cost")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAnnualCost(Guid id, CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await getVehicleAnnualCost.ExecuteAsync(
            new GetVehicleAnnualCostInput
            {
                ClerkUserId = identity.ClerkUserId,
                VehicleId = id
            },
            cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(result.Data!));
    }

    /// <summary>Updates declared vehicle fields and appends vehicle_field_changes.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateVehicleInput input,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.VehicleId = id;
        var result = await updateVehicle.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(result.Data!.Vehicle));
    }

    /// <summary>
    /// Soft-deletes the vehicle, sets status to inactive and stores why it was removed (design VD-07).
    /// </summary>
    /// <param name="id">Vehicle id.</param>
    /// <param name="reason">Required: <c>sold</c>, <c>no_longer</c> or <c>mistake</c>.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        Guid id,
        [FromQuery] string? reason,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await deleteVehicle.ExecuteAsync(
            new DeleteVehicleInput
            {
                ClerkUserId = identity.ClerkUserId,
                VehicleId = id,
                Reason = reason
            },
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(Result<object>.Success());
    }

    /// <summary>Quick odometer update: never goes backwards (422) and is logged in vehicle_field_changes.</summary>
    [HttpPatch("{id:guid}/odometer")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateOdometer(
        Guid id,
        [FromBody] UpdateVehicleOdometerInput input,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.VehicleId = id;
        var result = await updateVehicleOdometer.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(Result<object>.Success(result.Data!));
    }

    /// <summary>Dismisses the "Completa tu ficha" card (UX-08): sets profile_card_dismissed_at.</summary>
    [HttpPost("{id:guid}/profile-card/dismiss")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DismissProfileCard(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await dismissVehicleProfileCard.ExecuteAsync(
            new DismissVehicleProfileCardInput
            {
                ClerkUserId = identity.ClerkUserId,
                VehicleId = id
            },
            cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(Result<object>.Success(result.Data!));
    }

    /// <summary>Lists activity history for a vehicle.</summary>
    [HttpGet("{id:guid}/activities")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListActivities(Guid id, CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await listVehicleActivities.ExecuteAsync(
            new ListVehicleActivitiesInput
            {
                ClerkUserId = identity.ClerkUserId,
                VehicleId = id
            },
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(result.Data!.Items));
    }

    /// <summary>Closes the current activity and opens a new one.</summary>
    [HttpPost("{id:guid}/activities")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangeActivity(
        Guid id,
        [FromBody] ChangeVehicleActivityInput input,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.VehicleId = id;
        var result = await changeVehicleActivity.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return CreatedResult(result.Data!.Activity);
    }

    /// <summary>Lists expenses for a vehicle owned by the caller.</summary>
    [HttpGet("{id:guid}/expenses")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListExpenses(
        Guid id,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await listVehicleExpenses.ExecuteAsync(
            new ListVehicleExpensesInput
            {
                ClerkUserId = identity.ClerkUserId,
                VehicleId = id,
                From = from,
                To = to
            },
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(result.Data!.Items));
    }

    /// <summary>Creates an expense for a vehicle; may bump current odometer.</summary>
    [HttpPost("{id:guid}/expenses")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateExpense(
        Guid id,
        [FromBody] CreateExpenseInput input,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.VehicleId = id;
        var result = await createExpense.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return CreatedResult(result.Data!.Expense);
    }

    /// <summary>Lists fuel fill-ups for a vehicle owned by the caller.</summary>
    [HttpGet("{id:guid}/fuel-logs")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListFuelLogs(Guid id, CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await listVehicleFuelLogs.ExecuteAsync(
            new ListVehicleFuelLogsInput
            {
                ClerkUserId = identity.ClerkUserId,
                VehicleId = id
            },
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(result.Data!.Items));
    }

    /// <summary>Creates a fuel fill-up and its linked fuel expense in one transaction.</summary>
    [HttpPost("{id:guid}/fuel-logs")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateFuelLog(
        Guid id,
        [FromBody] CreateFuelLogInput input,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.VehicleId = id;
        var result = await createFuelLog.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return CreatedResult(result.Data!.FuelLog);
    }

    /// <summary>Lists incomes for a vehicle owned by the caller.</summary>
    [HttpGet("{id:guid}/incomes")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListIncomes(
        Guid id,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await listVehicleIncomes.ExecuteAsync(
            new ListVehicleIncomesInput
            {
                ClerkUserId = identity.ClerkUserId,
                VehicleId = id,
                From = from,
                To = to
            },
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(result.Data!.Items));
    }

    /// <summary>Creates an income for a vehicle; may bump current odometer when provided.</summary>
    [HttpPost("{id:guid}/incomes")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateIncome(
        Guid id,
        [FromBody] CreateIncomeInput input,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.VehicleId = id;
        var result = await createIncome.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return CreatedResult(result.Data!.Income);
    }

    /// <summary>Lists pending items (reminders and recurring costs) for a vehicle, most urgent first.</summary>
    /// <param name="id">Vehicle id.</param>
    /// <param name="status"><c>pending</c> (default), <c>done</c> or <c>all</c>.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    [HttpGet("{id:guid}/pending-items")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListPendingItems(
        Guid id,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await listVehiclePendingItems.ExecuteAsync(
            new ListVehiclePendingItemsInput
            {
                ClerkUserId = identity.ClerkUserId,
                VehicleId = id,
                Status = status
            },
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(result.Data!.Items));
    }

    /// <summary>Creates a pending item (concept plus due date and/or odometer).</summary>
    [HttpPost("{id:guid}/pending-items")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreatePendingItem(
        Guid id,
        [FromBody] CreatePendingItemInput input,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.VehicleId = id;
        var result = await createPendingItem.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return CreatedResult(result.Data!.PendingItem);
    }

    /// <summary>Lists people with access to the vehicle (design B-01).</summary>
    [HttpGet("{id:guid}/members")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListMembers(Guid id, CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await listVehicleMembers.ExecuteAsync(
            new ListVehicleMembersInput
            {
                ClerkUserId = identity.ClerkUserId,
                VehicleId = id
            },
            cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(result.Data!.Items));
    }

    /// <summary>Creates a single-use invitation link (7 days) for a role.</summary>
    [HttpPost("{id:guid}/members/invitations")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateInvitation(
        Guid id,
        [FromBody] CreateMemberInvitationInput input,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.VehicleId = id;
        var result = await createMemberInvitation.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return CreatedResult(new
        {
            memberId = result.Data!.MemberId,
            inviteUrl = result.Data.InviteUrl,
            inviteToken = result.Data.InviteToken,
            expiresAt = result.Data.ExpiresAt
        });
    }

    /// <summary>Updates a member's role (not owner).</summary>
    [HttpPut("{id:guid}/members/{memberId:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateMember(
        Guid id,
        Guid memberId,
        [FromBody] UpdateVehicleMemberInput input,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.VehicleId = id;
        input.MemberId = memberId;
        var result = await updateVehicleMember.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(result.Data!.Member));
    }

    /// <summary>Revokes a member's access (not owner).</summary>
    [HttpDelete("{id:guid}/members/{memberId:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RevokeMember(
        Guid id,
        Guid memberId,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await revokeVehicleMember.ExecuteAsync(
            new RevokeVehicleMemberInput
            {
                ClerkUserId = identity.ClerkUserId,
                VehicleId = id,
                MemberId = memberId
            },
            cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(new { memberId = result.Data!.MemberId }));
    }

    /// <summary>Lists attachments for a vehicle owned by the caller.</summary>
    [HttpGet("{id:guid}/attachments")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListAttachments(Guid id, CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await listVehicleAttachments.ExecuteAsync(
            new ListVehicleAttachmentsInput
            {
                ClerkUserId = identity.ClerkUserId,
                VehicleId = id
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
