using CarLedger.WebServices.Application.Attachments.UseCases.ListVehicleAttachments;
using CarLedger.WebServices.Application.Expenses.UseCases.CreateExpense;
using CarLedger.WebServices.Application.Expenses.UseCases.ListVehicleExpenses;
using CarLedger.WebServices.Application.FuelLogs.UseCases.CreateFuelLog;
using CarLedger.WebServices.Application.FuelLogs.UseCases.ListVehicleFuelLogs;
using CarLedger.WebServices.Application.Incomes.UseCases.CreateIncome;
using CarLedger.WebServices.Application.Incomes.UseCases.ListVehicleIncomes;
using CarLedger.WebServices.Application.RecurringCosts.UseCases.CreateRecurringCost;
using CarLedger.WebServices.Application.RecurringCosts.UseCases.ListVehicleRecurringCosts;
using CarLedger.WebServices.Application.Reminders.UseCases.CreateReminder;
using CarLedger.WebServices.Application.Reminders.UseCases.ListVehicleReminders;
using CarLedger.WebServices.Application.Vehicles.UseCases.ChangeVehicleActivity;
using CarLedger.WebServices.Application.Vehicles.UseCases.CreateVehicle;
using CarLedger.WebServices.Application.Vehicles.UseCases.DeleteVehicle;
using CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicle;
using CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicleSummary;
using CarLedger.WebServices.Application.Vehicles.UseCases.ListVehicleActivities;
using CarLedger.WebServices.Application.Vehicles.UseCases.ListVehicles;
using CarLedger.WebServices.Application.Vehicles.UseCases.UpdateVehicle;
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
    IListVehicleRemindersUseCase listVehicleReminders,
    ICreateReminderUseCase createReminder,
    IListVehicleRecurringCostsUseCase listVehicleRecurringCosts,
    ICreateRecurringCostUseCase createRecurringCost,
    IListVehicleAttachmentsUseCase listVehicleAttachments,
    IClerkIdentityResolver identityResolver) : ControllerBase
{
    /// <summary>Lists active vehicles owned by the caller, with current-month summary.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var identity = identityResolver.Resolve(User);
        if (identity is null)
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
        var identity = identityResolver.Resolve(User);
        if (identity is null)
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
        var identity = identityResolver.Resolve(User);
        if (identity is null)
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
        var identity = identityResolver.Resolve(User);
        if (identity is null)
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
        var identity = identityResolver.Resolve(User);
        if (identity is null)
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

    /// <summary>Soft-deletes the vehicle and sets status to inactive.</summary>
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

        var result = await deleteVehicle.ExecuteAsync(
            new DeleteVehicleInput
            {
                ClerkUserId = identity.ClerkUserId,
                VehicleId = id
            },
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(Result<object>.Success());
    }

    /// <summary>Lists activity history for a vehicle.</summary>
    [HttpGet("{id:guid}/activities")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListActivities(Guid id, CancellationToken cancellationToken)
    {
        var identity = identityResolver.Resolve(User);
        if (identity is null)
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
        var identity = identityResolver.Resolve(User);
        if (identity is null)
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
        var identity = identityResolver.Resolve(User);
        if (identity is null)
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
    public async Task<IActionResult> CreateExpense(
        Guid id,
        [FromBody] CreateExpenseInput input,
        CancellationToken cancellationToken)
    {
        var identity = identityResolver.Resolve(User);
        if (identity is null)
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
        var identity = identityResolver.Resolve(User);
        if (identity is null)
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
    public async Task<IActionResult> CreateFuelLog(
        Guid id,
        [FromBody] CreateFuelLogInput input,
        CancellationToken cancellationToken)
    {
        var identity = identityResolver.Resolve(User);
        if (identity is null)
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
        var identity = identityResolver.Resolve(User);
        if (identity is null)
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
        var identity = identityResolver.Resolve(User);
        if (identity is null)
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

    /// <summary>Lists reminders for a vehicle owned by the caller, ordered by proximity.</summary>
    [HttpGet("{id:guid}/reminders")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListReminders(Guid id, CancellationToken cancellationToken)
    {
        var identity = identityResolver.Resolve(User);
        if (identity is null)
        {
            return UnauthorizedResult();
        }

        var result = await listVehicleReminders.ExecuteAsync(
            new ListVehicleRemindersInput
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

    /// <summary>Creates a reminder for a vehicle (date and/or odometer trigger).</summary>
    [HttpPost("{id:guid}/reminders")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateReminder(
        Guid id,
        [FromBody] CreateReminderInput input,
        CancellationToken cancellationToken)
    {
        var identity = identityResolver.Resolve(User);
        if (identity is null)
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.VehicleId = id;
        var result = await createReminder.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return CreatedResult(result.Data!.Reminder);
    }

    /// <summary>Lists recurring costs for a vehicle owned by the caller.</summary>
    [HttpGet("{id:guid}/recurring-costs")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListRecurringCosts(Guid id, CancellationToken cancellationToken)
    {
        var identity = identityResolver.Resolve(User);
        if (identity is null)
        {
            return UnauthorizedResult();
        }

        var result = await listVehicleRecurringCosts.ExecuteAsync(
            new ListVehicleRecurringCostsInput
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

    /// <summary>Creates a recurring cost estimate for a vehicle.</summary>
    [HttpPost("{id:guid}/recurring-costs")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateRecurringCost(
        Guid id,
        [FromBody] CreateRecurringCostInput input,
        CancellationToken cancellationToken)
    {
        var identity = identityResolver.Resolve(User);
        if (identity is null)
        {
            return UnauthorizedResult();
        }

        input.ClerkUserId = identity.ClerkUserId;
        input.VehicleId = id;
        var result = await createRecurringCost.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return CreatedResult(result.Data!.RecurringCost);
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
        var identity = identityResolver.Resolve(User);
        if (identity is null)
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

    private static IActionResult CreatedResult(object data)
    {
        var response = ApiResponse.From(data, Array.Empty<Message>(), StatusCodes.Status201Created);
        return new ObjectResult(response) { StatusCode = StatusCodes.Status201Created };
    }

    private static IActionResult UnauthorizedResult() =>
        ResultHttpMapper.ToActionResult(
            Result<object>.Failure(
                ResultStatus.Unauthorized,
                new Message("UNAUTHORIZED", "Authentication is required.")));
}
