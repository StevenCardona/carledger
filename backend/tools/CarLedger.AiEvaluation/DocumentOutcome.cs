namespace CarLedger.AiEvaluation;

/// <summary>
/// What one document gave in one run: how long it took, the error code if it failed, and for each measured
/// field whether the read value matched the expected one (and the read value, shown only on request).
/// </summary>
public sealed class DocumentOutcome
{
    public required string DocumentName { get; init; }

    public required string Operation { get; init; }

    public required double Seconds { get; init; }

    public string? ErrorCode { get; init; }

    public Dictionary<string, FieldOutcome> Fields { get; init; } = [];
}
