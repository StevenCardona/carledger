using System.Text.Json.Serialization;

namespace CarLedger.WebServices.Persistence.Seed;

internal sealed class DivipolaSeedDocument
{
    [JsonPropertyName("source")]
    public string Source { get; init; } = string.Empty;

    [JsonPropertyName("sourceUrl")]
    public string SourceUrl { get; init; } = string.Empty;

    [JsonPropertyName("departments")]
    public List<DivipolaDepartmentRow> Departments { get; init; } = [];

    [JsonPropertyName("cities")]
    public List<DivipolaCityRow> Cities { get; init; } = [];
}

internal sealed class DivipolaDepartmentRow
{
    [JsonPropertyName("code")]
    public string Code { get; init; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;
}

internal sealed class DivipolaCityRow
{
    [JsonPropertyName("daneCode")]
    public string DaneCode { get; init; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("departmentCode")]
    public string DepartmentCode { get; init; } = string.Empty;
}
