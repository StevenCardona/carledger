using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace CarLedger.WebServices.Domain.Providers;

/// <summary>Normalizes provider names for uniqueness (design B-03).</summary>
public static partial class ProviderNameNormalizer
{
    public static string Normalize(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return string.Empty;
        }

        var trimmed = name.Trim().ToLowerInvariant();
        var normalized = trimmed.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalized.Length);
        foreach (var ch in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            sb.Append(ch);
        }

        var withoutMarks = sb.ToString().Normalize(NormalizationForm.FormC);
        return CollapsedSpaces().Replace(withoutMarks, " ").Trim();
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex CollapsedSpaces();
}
