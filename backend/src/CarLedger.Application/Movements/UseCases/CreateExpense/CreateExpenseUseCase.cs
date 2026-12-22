using CarLedger.Application.Movements.Rules;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Application.Vehicles;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Movements;
using CarLedger.Models.People;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Movements.UseCases.CreateExpense;

/// <summary>
/// Records a one-off expense: a km becomes an odometer reading (no regression), and an amount far above the
/// vehicle's average is checked with the user before saving.
/// </summary>
public class CreateExpenseUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IRepository<Expense> expenses,
    IReadOnlyRepository<ExpenseConcept> expenseConcepts,
    IRepository<OdometerReading> odometerReadings,
    IReadOnlyRepository<Person> people,
    IReadOnlyRepository<DriverAssignment> assignments,
    IUnitOfWork unitOfWork,
    ExpenseReader expenseReader,
    MovementWarningRules warningRules)
{
    public async Task<Result<ExpenseOutput>> ExecuteAsync(
        Guid actorId,
        Guid vehicleId,
        CreateExpenseInput input,
        CancellationToken cancellationToken)
    {
        bool isOwnVehicle = await vehicles.AnyAsync(
            vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId,
            cancellationToken);
        if (!isOwnVehicle)
        {
            return Fail(VehicleErrors.NotFound());
        }

        DateOnly date = input.Date ?? BogotaClock.Today();
        ExpenseFields fields = new(input.ConceptId, input.Amount, date, input.Provider, input.Description);
        Error? fieldsError = await fields.ValidateAsync(expenseConcepts, BogotaClock.Today(), cancellationToken);
        if (fieldsError is not null)
        {
            return Fail(fieldsError);
        }

        if (input.Km is not null)
        {
            Error? kmError = await MovementOdometer.CheckAsync(odometerReadings, vehicleId, input.Km.Value, date, cancellationToken);
            if (kmError is not null)
            {
                return Fail(kmError);
            }
        }

        Result<MovementPerson?> person = await MovementPeople.ResolveAsync(
            people, assignments, actorId, vehicleId, input.PersonId, true, cancellationToken);
        if (person.Error is not null)
        {
            return Fail(person.Error);
        }

        List<decimal> otherAmounts = await ExpenseQueries.OtherAmountsAsync(expenses, vehicleId, null, cancellationToken);
        List<MovementWarning> warnings = BuildExpenseWarnings.For(input.Amount!.Value, otherAmounts, warningRules);
        bool needsConfirmation = warnings.Count > 0 && !input.AcceptWarnings;
        if (needsConfirmation)
        {
            return Fail(MovementErrors.NeedsConfirmation(warnings));
        }

        Expense expense = new() { VehicleId = vehicleId, Km = input.Km, PersonId = person.Value?.Id };
        fields.CopyTo(expense);
        expenses.Add(expense);
        if (input.Km is not null)
        {
            MovementOdometer.AddReading(odometerReadings, vehicleId, input.Km.Value, date, OdometerSource.Expense);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        ExpenseOutput output = await expenseReader.ReadAsync(vehicleId, expense.Id, cancellationToken);

        return Result<ExpenseOutput>.Success(output);
    }

    private static Result<ExpenseOutput> Fail(Error error)
    {
        return Result<ExpenseOutput>.Failure(error);
    }
}
