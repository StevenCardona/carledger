namespace CarLedger.Application.Vehicles;

/// <summary>
/// Result of comparing the form with the card: fields that differ, and must-match fields the AI could not read.
/// </summary>
public record CardVerification(IReadOnlyList<CardDifference> Differences, IReadOnlyList<string> UnreadFields)
{
    public bool IsValid
    {
        get
        {
            bool isValid = Differences.Count == 0 && UnreadFields.Count == 0;

            return isValid;
        }
    }
}
