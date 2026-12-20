using CarLedger.Infrastructure.Ai;

namespace CarLedger.AiEvaluation;

/// <summary>
/// One provider and model to measure (section <c>Evaluation:Runs</c> of evaluation.json).
/// </summary>
public sealed class EvaluationRun
{
    public AiProviderKind Provider { get; set; }

    public string Model { get; set; } = string.Empty;

    public int? GpuLayers { get; set; }
}
