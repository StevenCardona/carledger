namespace CarLedger.Application.Movements;

/// <summary>
/// Optional free text of a movement: trimmed, and empty becomes none.
/// </summary>
public static class MovementText
{
    public static string? Clean(string? text)
    {
        string trimmed = text?.Trim() ?? string.Empty;
        if (trimmed.Length == 0)
        {
            return null;
        }

        return trimmed;
    }
}
