using CarLedger.Application.Legal.Rules;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Application.Vehicles;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Legal;
using CarLedger.Models.Movements;
using CarLedger.Models.Profile;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Legal.UseCases.RecordObligationPayment;

/// <summary>
/// Records what the user paid for a document: saves the expense under its concept (KB §7.2) with the rule id,
/// and the document takes that amount and its next due date (KB §6.3).
/// </summary>
public class RecordObligationPaymentUseCase(
    VehicleObligationsReader obligationsReader,
    IReadOnlyRepository<User> users,
    IReadOnlyRepository<ExpenseConcept> expenseConcepts,
    IRepository<Expense> expenses,
    IRepository<Obligation> obligations,
    IUnitOfWork unitOfWork)
{
    private const decimal MaxAmount = 99_999_999_999m;

    public async Task<Result<ObligationOutput>> ExecuteAsync(
        Guid actorId,
        Guid vehicleId,
        ObligationType type,
        RecordObligationPaymentInput input,
        CancellationToken cancellationToken)
    {
        DateOnly today = BogotaClock.Today();
        VehicleObligations? vehicleObligations = await obligationsReader.ReadAsync(actorId, vehicleId, today, cancellationToken);
        if (vehicleObligations is null)
        {
            return Result<ObligationOutput>.Failure(VehicleErrors.NotFound());
        }

        VehicleObligation? current = vehicleObligations.Items.FirstOrDefault(item => item.Rule.Obligation == type);
        if (current is null)
        {
            return Result<ObligationOutput>.Failure(LegalErrors.NotApplicable());
        }

        string? conceptCode = ObligationExpenseConcept.CodeFor(type);
        if (conceptCode is null)
        {
            return Result<ObligationOutput>.Failure(LegalErrors.NotPayable());
        }

        Error? inputError = Validate(input, today);
        if (inputError is not null)
        {
            return Result<ObligationOutput>.Failure(inputError);
        }

        DateOnly paidOn = input.PaidOn!.Value;
        decimal amount = input.Amount!.Value;
        DateOnly? nextDueDate = CalculateObligationDueDate.NextDueDateAfterPayment(current.Rule, paidOn, input.ValidUntil);
        if (nextDueDate is null)
        {
            return Result<ObligationOutput>.Failure(Error.Validation(
                "obligation.valid_until_required", "Escribe hasta cuándo es válido el documento.", new { field = "validUntil" }));
        }

        ExpenseConcept concept = await expenseConcepts.Query()
            .FirstAsync(candidate => candidate.Code == conceptCode, cancellationToken);
        expenses.Add(new Expense
        {
            VehicleId = vehicleId,
            ConceptId = concept.Id,
            Amount = amount,
            Date = paidOn,
            RuleId = current.Rule.Id
        });

        Obligation record = await SaveRecordAsync(current, vehicleId, paidOn, amount, nextDueDate.Value, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        User user = (await users.GetByIdAsync(actorId, cancellationToken))!;
        VehicleObligation paid = current with { Record = record, NextDueDate = record.NextDueDate };
        ObligationOutput output = ObligationOutput.From(paid, today, user.AlertLeadDays);

        return Result<ObligationOutput>.Success(output);
    }

    private async Task<Obligation> SaveRecordAsync(
        VehicleObligation current,
        Guid vehicleId,
        DateOnly paidOn,
        decimal amount,
        DateOnly nextDueDate,
        CancellationToken cancellationToken)
    {
        // The reader's record is not tracked; GetByIdAsync gives the tracked one to change.
        Obligation? record = null;
        if (current.Record is not null)
        {
            record = await obligations.GetByIdAsync(current.Record.Id, cancellationToken);
        }

        if (record is null)
        {
            record = new Obligation { VehicleId = vehicleId, Type = current.Rule.Obligation };
            obligations.Add(record);
        }

        record.LastPaidOn = paidOn;
        record.LastPaidAmount = amount;
        record.NextDueDate = nextDueDate;
        record.RuleId = current.Rule.Id;

        return record;
    }

    private static Error? Validate(RecordObligationPaymentInput input, DateOnly today)
    {
        bool isInvalidAmount = input.Amount is null or <= 0 or > MaxAmount;
        if (isInvalidAmount)
        {
            return Error.Validation("obligation.invalid_amount", "Escribe cuánto pagaste.", new { field = "amount" });
        }

        bool isInvalidPaidOn = input.PaidOn is null || input.PaidOn > today;
        if (isInvalidPaidOn)
        {
            return Error.Validation("obligation.invalid_paid_on", "Escribe la fecha del pago; no puede ser futura.", new { field = "paidOn" });
        }

        bool isInvalidValidUntil = input.ValidUntil is not null && input.ValidUntil <= input.PaidOn;
        if (isInvalidValidUntil)
        {
            return Error.Validation(
                "obligation.invalid_valid_until", "La fecha de vencimiento debe ser después del pago.", new { field = "validUntil" });
        }

        return null;
    }
}
