using CarLedger.Application.Movements.Rules;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Application.Vehicles;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Movements;
using CarLedger.Models.People;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Movements.UseCases.UpdateExpense;

/// <summary>
/// Changes an expense, except its km. A document payment (BC-07) cannot be changed here.
/// </summary>
public class UpdateExpenseUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IRepository<Expense> expenses,
    IReadOnlyRepository<ExpenseConcept> expenseConcepts,
    IReadOnlyRepository<Person> people,
    IReadOnlyRepository<DriverAssignment> assignments,
    IUnitOfWork unitOfWork,
    ExpenseReader expenseReader,
    MovementWarningRules warningRules)
{
    public async Task<Result<ExpenseOutput>> ExecuteAsync(
        Guid actorId,
        Guid vehicleId,
        Guid expenseId,
        UpdateExpenseInput input,
        CancellationToken cancellationToken)
    {
        bool isOwnVehicle = await vehicles.AnyAsync(
            vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId,
            cancellationToken);
        if (!isOwnVehicle)
        {
            return Fail(VehicleErrors.NotFound());
        }

        Expense? expense = await expenses.GetByIdAsync(expenseId, cancellationToken);
        if (expense is null || expense.VehicleId != vehicleId)
        {
            return Fail(MovementErrors.ExpenseNotFound());
        }

        if (expense.RuleId is not null)
        {
            return Fail(MovementErrors.FromDocument());
        }

        DateOnly date = input.Date ?? expense.Date;
        bool isDateChangeWithKm = expense.Km is not null && date != expense.Date;
        if (isDateChangeWithKm)
        {
            return Fail(MovementErrors.DateLocked());
        }

        ExpenseFields fields = new(input.ConceptId, input.Amount, date, input.Provider, input.Description);
        Error? fieldsError = await fields.ValidateAsync(expenseConcepts, BogotaClock.Today(), cancellationToken);
        if (fieldsError is not null)
        {
            return Fail(fieldsError);
        }

        Result<MovementPerson?> person = await MovementPeople.ResolveAsync(
            people, assignments, actorId, vehicleId, input.PersonId, false, cancellationToken);
        if (person.Error is not null)
        {
            return Fail(person.Error);
        }

        List<decimal> otherAmounts = await ExpenseQueries.OtherAmountsAsync(expenses, vehicleId, expenseId, cancellationToken);
        List<MovementWarning> warnings = BuildExpenseWarnings.For(input.Amount!.Value, otherAmounts, warningRules);
        bool needsConfirmation = warnings.Count > 0 && !input.AcceptWarnings;
        if (needsConfirmation)
        {
            return Fail(MovementErrors.NeedsConfirmation(warnings));
        }

        fields.CopyTo(expense);
        expense.PersonId = person.Value?.Id;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        ExpenseOutput output = await expenseReader.ReadAsync(vehicleId, expenseId, cancellationToken);

        return Result<ExpenseOutput>.Success(output);
    }

    private static Result<ExpenseOutput> Fail(Error error)
    {
        return Result<ExpenseOutput>.Failure(error);
    }
}
