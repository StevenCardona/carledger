using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Legal;
using CarLedger.Models.Movements;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Movements;

/// <summary>
/// Builds expense outputs with their concept, category, driver name and receipt.
/// </summary>
public class ExpenseReader(
    IReadOnlyRepository<Expense> expenses,
    IReadOnlyRepository<Attachment> attachments)
{
    public async Task<Dictionary<Guid, ExpenseOutput>> ReadManyAsync(
        Guid vehicleId,
        IReadOnlyCollection<Guid> expenseIds,
        CancellationToken cancellationToken)
    {
        if (expenseIds.Count == 0)
        {
            return [];
        }

        List<Expense> wanted = await expenses.Query()
            .Include(expense => expense.Concept)
            .ThenInclude(concept => concept!.Category)
            .Include(expense => expense.Person)
            .Where(expense => expense.VehicleId == vehicleId && expenseIds.Contains(expense.Id))
            .ToListAsync(cancellationToken);

        List<Guid> withReceipt = await attachments.Query()
            .Where(attachment => attachment.OwnerType == AttachmentOwnerType.Expense && expenseIds.Contains(attachment.OwnerId))
            .Select(attachment => attachment.OwnerId)
            .ToListAsync(cancellationToken);

        Dictionary<Guid, ExpenseOutput> outputs = wanted.ToDictionary(
            expense => expense.Id,
            expense => new ExpenseOutput(
                expense.Id,
                expense.VehicleId,
                expense.ConceptId,
                expense.Concept!.Code,
                expense.Concept.Name,
                expense.Concept.Category!.Code,
                expense.Concept.Category.Name,
                expense.Amount,
                expense.Date,
                expense.Km,
                expense.Provider,
                expense.Description,
                expense.PersonId,
                expense.Person?.FullName,
                expense.RuleId is not null,
                withReceipt.Contains(expense.Id)));

        return outputs;
    }

    public async Task<ExpenseOutput> ReadAsync(Guid vehicleId, Guid expenseId, CancellationToken cancellationToken)
    {
        Dictionary<Guid, ExpenseOutput> outputs = await ReadManyAsync(vehicleId, [expenseId], cancellationToken);

        return outputs[expenseId];
    }
}
