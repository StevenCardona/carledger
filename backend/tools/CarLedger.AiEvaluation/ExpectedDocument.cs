namespace CarLedger.AiEvaluation;

/// <summary>
/// One document of the test set: its picture files and the values written by hand (property name of the reading
/// → text exactly as printed, or null when the document does not show it). Only the listed fields are measured.
/// </summary>
public sealed class ExpectedDocument
{
    public string Name { get; set; } = string.Empty;

    public string Operation { get; set; } = string.Empty;

    public List<string> Files { get; set; } = [];

    public Dictionary<string, string?> Expected { get; set; } = [];
}
