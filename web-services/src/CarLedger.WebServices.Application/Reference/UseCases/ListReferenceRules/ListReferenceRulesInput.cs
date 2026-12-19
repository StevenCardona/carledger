namespace CarLedger.WebServices.Application.Reference.UseCases.ListReferenceRules;

public sealed class ListReferenceRulesInput
{
    public string? Type { get; set; }

    public Guid? CityId { get; set; }

    public Guid? VehicleClassId { get; set; }

    /// <summary>Defaults to today (Colombia) when omitted.</summary>
    public DateOnly? AsOf { get; set; }
}
