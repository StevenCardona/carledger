using CarLedger.Application.Movements;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Maintenance;
using CarLedger.Models.Movements;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Dashboard;

/// <summary>
/// What came in and went out per vehicle and month (KB §10): fuel logs, expenses, maintenance and incomes summed in SQL,
/// plus what the fixed quotas paid (computed with the BC-10 rule, since assumed quotas are not rows).
/// </summary>
public class VehicleMoneyReader(
    IReadOnlyRepository<FuelLog> fuelLogs,
    IReadOnlyRepository<Expense> expenses,
    IReadOnlyRepository<MaintenanceRecord> maintenanceRecords,
    IReadOnlyRepository<Income> incomes,
    IReadOnlyRepository<ExpenseConcept> expenseConcepts)
{
    public const string FuelCategory = "fuel";
    public const string MaintenanceCategory = "maintenance";
    public const string OtherCategory = "other";

    public async Task<List<VehicleMoney>> ReadAsync(
        IReadOnlyCollection<Guid> vehicleIds,
        DateOnly from,
        DateOnly toExclusive,
        IReadOnlyCollection<FixedQuotaWithStanding> quotas,
        CancellationToken cancellationToken)
    {
        List<VehicleMoney> money = [];
        if (vehicleIds.Count == 0)
        {
            return money;
        }

        IQueryable<VehicleMoneyRow> fuel = fuelLogs.Query()
            .Where(fuelLog => vehicleIds.Contains(fuelLog.VehicleId) && fuelLog.Date >= from && fuelLog.Date < toExclusive)
            .GroupBy(fuelLog => new { fuelLog.VehicleId, fuelLog.Date.Year, fuelLog.Date.Month })
            .Select(group => new VehicleMoneyRow
            {
                VehicleId = group.Key.VehicleId,
                Year = group.Key.Year,
                Month = group.Key.Month,
                CategoryCode = FuelCategory,
                IsReceived = false,
                Amount = group.Sum(fuelLog => fuelLog.Amount)
            });
        IQueryable<VehicleMoneyRow> spent = expenses.Query()
            .Where(expense => vehicleIds.Contains(expense.VehicleId) && expense.Date >= from && expense.Date < toExclusive)
            .GroupBy(expense => new { expense.VehicleId, expense.Date.Year, expense.Date.Month, expense.Concept!.Category!.Code })
            .Select(group => new VehicleMoneyRow
            {
                VehicleId = group.Key.VehicleId,
                Year = group.Key.Year,
                Month = group.Key.Month,
                CategoryCode = group.Key.Code,
                IsReceived = false,
                Amount = group.Sum(expense => expense.Amount)
            });
        IQueryable<VehicleMoneyRow> maintenance = maintenanceRecords.Query()
            .Where(record => vehicleIds.Contains(record.VehicleId) && record.Date >= from && record.Date < toExclusive)
            .GroupBy(record => new { record.VehicleId, record.Date.Year, record.Date.Month })
            .Select(group => new VehicleMoneyRow
            {
                VehicleId = group.Key.VehicleId,
                Year = group.Key.Year,
                Month = group.Key.Month,
                CategoryCode = MaintenanceCategory,
                IsReceived = false,
                Amount = group.Sum(record => record.TotalCost)
            });
        IQueryable<VehicleMoneyRow> received = incomes.Query()
            .Where(income => vehicleIds.Contains(income.VehicleId) && income.Date >= from && income.Date < toExclusive)
            .GroupBy(income => new { income.VehicleId, income.Date.Year, income.Date.Month })
            .Select(group => new VehicleMoneyRow
            {
                VehicleId = group.Key.VehicleId,
                Year = group.Key.Year,
                Month = group.Key.Month,
                CategoryCode = null,
                IsReceived = true,
                Amount = group.Sum(income => income.Amount)
            });

        // One round trip: the four sums go to the database as a single UNION ALL.
        List<VehicleMoneyRow> rows = await fuel
            .Concat(spent)
            .Concat(maintenance)
            .Concat(received)
            .ToListAsync(cancellationToken);
        money.AddRange(rows.Select(row => new VehicleMoney(row.VehicleId, row.Year, row.Month, row.CategoryCode, row.IsReceived, row.Amount)));

        List<Guid> conceptIds = quotas
            .Where(quota => quota.Quota.ExpenseConceptId is not null)
            .Select(quota => quota.Quota.ExpenseConceptId!.Value)
            .Distinct()
            .ToList();
        Dictionary<Guid, string> categoryOfConcept = [];
        if (conceptIds.Count > 0)
        {
            categoryOfConcept = await expenseConcepts.Query()
                .Where(concept => conceptIds.Contains(concept.Id))
                .Select(concept => new { concept.Id, CategoryCode = concept.Category!.Code })
                .ToDictionaryAsync(concept => concept.Id, concept => concept.CategoryCode, cancellationToken);
        }

        foreach (FixedQuotaWithStanding quota in quotas.Where(quota => vehicleIds.Contains(quota.Quota.VehicleId)))
        {
            bool isIncoming = quota.Quota.Direction == QuotaDirection.Incoming;
            string? categoryCode = isIncoming
                ? null
                : categoryOfConcept.GetValueOrDefault(quota.Quota.ExpenseConceptId ?? Guid.Empty) ?? OtherCategory;
            IEnumerable<VehicleMoney> paid = quota.Standing.Payments
                .Where(payment => payment.Date >= from && payment.Date < toExclusive)
                .GroupBy(payment => (payment.Date.Year, payment.Date.Month))
                .Select(group => new VehicleMoney(
                    quota.Quota.VehicleId,
                    group.Key.Year,
                    group.Key.Month,
                    categoryCode,
                    isIncoming,
                    group.Sum(payment => payment.Amount)));
            money.AddRange(paid);
        }

        return money;
    }
}
