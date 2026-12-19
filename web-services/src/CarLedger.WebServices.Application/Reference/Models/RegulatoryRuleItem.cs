namespace CarLedger.WebServices.Application.Reference.Models;

/// <summary>Approved regulatory rule for GET /reference/rules.</summary>
public sealed class RegulatoryRuleItem
{
    public required Guid Id { get; init; }

    public required string Type { get; init; }

    public Guid? CityId { get; init; }

    public Guid? DepartmentId { get; init; }

    public Guid? VehicleClassId { get; init; }

    public Guid? ServiceTypeId { get; init; }

    /// <summary>Parsed <c>parameters_json</c> object (or raw JSON element).</summary>
    public required object Params { get; init; }

    public required DateOnly ValidFrom { get; init; }

    public DateOnly? ValidTo { get; init; }

    public string? Source { get; init; }
}
