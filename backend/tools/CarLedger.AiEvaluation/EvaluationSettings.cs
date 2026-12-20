namespace CarLedger.AiEvaluation;

/// <summary>
/// Section <c>Evaluation</c> of evaluation.json.
/// </summary>
public sealed class EvaluationSettings
{
    public int RequestTimeoutSeconds { get; set; } = 240;

    public List<EvaluationRun> Runs { get; set; } = [];
}
