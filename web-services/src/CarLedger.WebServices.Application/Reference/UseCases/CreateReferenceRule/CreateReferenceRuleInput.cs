using System.Text.Json;

namespace CarLedger.WebServices.Application.Reference.UseCases.CreateReferenceRule;

public sealed class CreateReferenceRuleInput
{
    public string Type { get; set; } = string.Empty;

    public Guid? CityId { get; set; }

    public Guid? DepartmentId { get; set; }

    public Guid? VehicleClassId { get; set; }

    public Guid? ServiceTypeId { get; set; }

    public JsonElement? Parameters { get; set; }

    public DateOnly ValidFrom { get; set; }

    public DateOnly? ValidTo { get; set; }

    public string? SourceUrl { get; set; }

    public string? SourceHash { get; set; }
}
