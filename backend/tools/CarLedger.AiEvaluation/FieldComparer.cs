using System.Globalization;
using System.Text;

namespace CarLedger.AiEvaluation;

/// <summary>
/// Compares a read value with the expected one ignoring case, accents, spaces and punctuation: what matters is
/// the same letters and digits. Null and empty are the same ("the document does not show it").
/// </summary>
public static class FieldComparer
{
    public static bool AreEqual(string? expected, string? read)
    {
        string normalizedExpected = Normalize(expected);
        string normalizedRead = Normalize(read);

        return normalizedExpected == normalizedRead;
    }

    private static string Normalize(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        string decomposed = text.Normalize(NormalizationForm.FormD);
        StringBuilder builder = new();

        foreach (char character in decomposed)
        {
            UnicodeCategory category = CharUnicodeInfo.GetUnicodeCategory(character);
            if (category == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if (char.IsLetterOrDigit(character))
            {
                builder.Append(char.ToUpperInvariant(character));
            }
        }

        return builder.ToString();
    }
}
