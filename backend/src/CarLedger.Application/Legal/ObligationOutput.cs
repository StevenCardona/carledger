using CarLedger.Application.Legal.Rules;
using CarLedger.Application.Shared.Alerts;
using CarLedger.Models.Legal;

namespace CarLedger.Application.Legal;

/// <summary>
/// One document of a vehicle as the API returns it. EstimatedAnnualAmount null means "Sin datos".
/// </summary>
public record ObligationOutput(
    ObligationType Type,
    ObligationStatus Status,
    DateOnly? NextDueDate,
    DateOnly? LastPaidOn,
    decimal? LastPaidAmount,
    decimal? EstimatedAnnualAmount,
    int? PeriodMonths,
    bool IsPayable,
    string RuleId,
    string Source,
    string? SourceUrl,
    string Help)
{
    public static ObligationOutput From(VehicleObligation item, DateOnly today, int alertLeadDays)
    {
        ObligationStatus status = CalculateObligationStatus.Calculate(item.NextDueDate, today, alertLeadDays);
        bool isPayable = ObligationExpenseConcept.CodeFor(item.Rule.Obligation) is not null;

        ObligationOutput output = new(
            item.Rule.Obligation,
            status,
            item.NextDueDate,
            item.Record?.LastPaidOn,
            item.Record?.LastPaidAmount,
            item.Rule.Effect.AnnualAmount,
            item.Rule.Effect.PeriodMonths,
            isPayable,
            item.Rule.Id,
            item.Rule.Source,
            item.Rule.SourceUrl,
            item.Rule.Help);

        return output;
    }
}
