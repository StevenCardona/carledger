namespace CarLedger.Application.Shared.Ai;

/// <summary>
/// Checks shared by the document readings.
/// </summary>
public static class ReadingProblem
{
    /// <summary>
    /// A reading where every field is empty means the model saw nothing useful (wrong picture, too dark).
    /// </summary>
    public static string? WhenAllEmpty(IEnumerable<string?> fieldValues)
    {
        bool hasAnyValue = fieldValues.Any(fieldValue => !string.IsNullOrWhiteSpace(fieldValue));
        if (hasAnyValue)
        {
            return null;
        }

        return "every field is empty";
    }
}
