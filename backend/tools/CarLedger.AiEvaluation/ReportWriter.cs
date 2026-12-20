namespace CarLedger.AiEvaluation;

/// <summary>
/// Prints the results as markdown, ready to paste in the spec. Read values are shown only on request
/// (<c>--show-values</c>) because they are personal data.
/// </summary>
public static class ReportWriter
{
    public static void Write(
        string runTitle,
        IReadOnlyList<DocumentOutcome> outcomes,
        bool showValues,
        TextWriter output)
    {
        output.WriteLine();
        output.WriteLine($"## {runTitle}");
        output.WriteLine();
        output.WriteLine("| Operation | Documents | Fields correct | Average seconds | Failed documents |");
        output.WriteLine("| --- | --- | --- | --- | --- |");

        IEnumerable<IGrouping<string, DocumentOutcome>> byOperation = outcomes.GroupBy(outcome => outcome.Operation);
        foreach (IGrouping<string, DocumentOutcome> group in byOperation)
        {
            int documents = group.Count();
            int failed = group.Count(outcome => outcome.ErrorCode is not null);
            int totalFields = group.Sum(outcome => outcome.Fields.Count);
            int correctFields = group.Sum(outcome => outcome.Fields.Values.Count(field => field.IsCorrect));
            double averageSeconds = group.Average(outcome => outcome.Seconds);
            string percentage = FormatPercentage(correctFields, totalFields);

            output.WriteLine(
                $"| {group.Key} | {documents} | {correctFields}/{totalFields} ({percentage}) | {averageSeconds:F1} | {failed} |");
        }

        WriteFieldTable(outcomes, showValues, output);
    }

    private static void WriteFieldTable(IReadOnlyList<DocumentOutcome> outcomes, bool showValues, TextWriter output)
    {
        output.WriteLine();
        output.WriteLine("| Document | Field | Result |");
        output.WriteLine("| --- | --- | --- |");

        foreach (DocumentOutcome outcome in outcomes)
        {
            if (outcome.ErrorCode is not null)
            {
                output.WriteLine($"| {outcome.DocumentName} | (all) | error `{outcome.ErrorCode}` |");
                continue;
            }

            foreach (KeyValuePair<string, FieldOutcome> field in outcome.Fields)
            {
                string result = DescribeField(field.Value, showValues);
                output.WriteLine($"| {outcome.DocumentName} | {field.Key} | {result} |");
            }
        }
    }

    private static string DescribeField(FieldOutcome field, bool showValues)
    {
        if (field.IsCorrect)
        {
            return "ok";
        }

        if (showValues)
        {
            return $"WRONG: read `{field.ReadValue ?? "null"}`, expected `{field.ExpectedValue ?? "null"}`";
        }

        return "WRONG";
    }

    private static string FormatPercentage(int correct, int total)
    {
        if (total == 0)
        {
            return "n/a";
        }

        double percentage = 100.0 * correct / total;

        return $"{percentage:F0}%";
    }
}
