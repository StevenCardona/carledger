using CarLedger.WebServices.Application.Policies.Validation;
using CarLedger.WebServices.Application.Providers;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Providers;
using CarLedger.WebServices.Domain.Ports;
using CarLedger.WebServices.Domain.ValueObjects;

namespace CarLedger.WebServices.Application.Policies;

/// <summary>Applies writable fields to an <see cref="InsurancePolicy"/> (shared by create/update).</summary>
internal static class PolicyWriter
{
    /// <summary>Returns a 422 message when a business rule fails; otherwise mutates the policy.</summary>
    public static async Task<Message?> ApplyAsync(
        InsurancePolicy policy,
        IPolicyWritableFields fields,
        IRepository<Provider> providerRepository,
        Guid? cityId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        if (fields.EndsOn < fields.StartsOn)
        {
            return new Message(
                "POLICY_DATES_INVALID",
                "La fecha de vencimiento no puede ser anterior a la de inicio.");
        }

        Guid? insurerId = null;
        if (fields.InsurerProviderId is not null || !string.IsNullOrWhiteSpace(fields.InsurerProviderName))
        {
            var insurer = await ProviderResolver.ResolveAsync(
                providerRepository,
                fields.InsurerProviderId,
                fields.InsurerProviderName,
                ProviderTypes.Insurer,
                cityId,
                userId,
                cancellationToken);
            if (insurer is null)
            {
                return new Message(
                    "INSURER_INVALID",
                    "No encontramos esa aseguradora. Elige una de la lista o escribe su nombre.");
            }

            insurerId = insurer.Id;
        }

        var paymentMode = string.IsNullOrWhiteSpace(fields.PaymentMode)
            ? InsurancePaymentModes.Single
            : InsurancePaymentModes.Normalize(fields.PaymentMode);

        policy.InsurerProviderId = insurerId;
        policy.PolicyType = InsurancePolicyTypes.Normalize(fields.PolicyType);
        policy.PolicyNumber = NormalizeOptional(fields.PolicyNumber);
        policy.CoverageNotes = NormalizeOptional(fields.CoverageNotes);
        policy.PremiumTotal = new Money(
            fields.PremiumTotal,
            string.IsNullOrWhiteSpace(fields.Currency) ? Money.DefaultCurrency : fields.Currency);
        policy.PaymentMode = paymentMode;
        if (paymentMode == InsurancePaymentModes.Installments)
        {
            policy.InstallmentsCount = fields.InstallmentsCount;
            policy.InstallmentAmount = fields.InstallmentAmount
                ?? Math.Round(fields.PremiumTotal / fields.InstallmentsCount!.Value, 2);
        }
        else
        {
            policy.InstallmentsCount = null;
            policy.InstallmentAmount = null;
        }

        policy.StartsOn = fields.StartsOn;
        policy.EndsOn = fields.EndsOn;
        return null;
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
