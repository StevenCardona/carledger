using CarLedger.WebServices.Application.Expenses.Validation;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Ports;

namespace CarLedger.WebServices.Application.Expenses;

/// <summary>
/// Derives <c>expenses.is_corrective</c> (design B-10) and checks the optional policy link (design B-05).
/// </summary>
internal static class ExpenseHealthFlags
{
    /// <summary>
    /// A <c>corrective</c> maintenance always marks the expense as corrective;
    /// otherwise the explicit flag is honored (default false).
    /// </summary>
    public static bool ResolveIsCorrective(IExpenseWritableFields fields) =>
        fields.IsCorrective == true
        || (fields.Maintenance is not null
            && MaintenanceTypes.Normalize(fields.Maintenance.Type) == MaintenanceTypes.Corrective);

    /// <summary>Returns a validation message when the policy does not exist or belongs to another vehicle.</summary>
    public static async Task<Message?> ValidatePolicyAsync(
        IReadOnlyRepository<InsurancePolicy> policyReadRepository,
        Guid? policyId,
        Guid vehicleId,
        CancellationToken cancellationToken)
    {
        if (policyId is null)
        {
            return null;
        }

        var policy = await policyReadRepository.GetByIdAsync(policyId.Value, cancellationToken);
        return policy is null || policy.VehicleId != vehicleId
            ? new Message("POLICY_NOT_FOUND", "Policy was not found.")
            : null;
    }
}
