using LMKit.Model;

namespace CarLedger.AiEvaluation;

/// <summary>
/// Lists the LM-Kit models that can read pictures, to pick the local model of <c>evaluation.json</c>.
/// </summary>
public static class ModelCatalog
{
    public static void PrintVisionModels(TextWriter output)
    {
        List<ModelCard> cards = ModelCard.GetPredefinedModelCards(dropSmallerModels: false)
            .Where(card => card.Capabilities.HasFlag(ModelCapabilities.Vision))
            .OrderBy(card => card.FileSize)
            .ToList();

        output.WriteLine("| Model id | Size (GB) | Context | OCR |");
        output.WriteLine("| --- | --- | --- | --- |");

        foreach (ModelCard card in cards)
        {
            double sizeInGigabytes = card.FileSize / 1_000_000_000.0;
            bool hasOcr = card.Capabilities.HasFlag(ModelCapabilities.OCR);
            output.WriteLine($"| {card.ModelID} | {sizeInGigabytes:F1} | {card.ContextLength} | {(hasOcr ? "yes" : "")} |");
        }
    }
}
