using CarLedger.WebServices.Domain.Entities.Operations;

namespace CarLedger.WebServices.Application.Policies.Models;

internal static class PolicyMapper
{
    public static PolicyItem ToItem(InsurancePolicy policy, decimal paidAmount) =>
        new()
        {
            Id = policy.Id,
            VehicleId = policy.VehicleId,
            InsurerProviderId = policy.InsurerProviderId,
            PolicyType = policy.PolicyType,
            PolicyNumber = policy.PolicyNumber,
            CoverageNotes = policy.CoverageNotes,
            PremiumTotal = policy.PremiumTotal.Amount,
            PaymentMode = policy.PaymentMode,
            InstallmentsCount = policy.InstallmentsCount,
            InstallmentAmount = policy.InstallmentAmount,
            StartsOn = policy.StartsOn,
            EndsOn = policy.EndsOn,
            Status = policy.Status,
            PaidAmount = paidAmount,
            Currency = policy.PremiumTotal.Currency
        };
}
