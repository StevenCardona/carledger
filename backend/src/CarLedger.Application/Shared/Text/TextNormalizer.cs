using System.Globalization;
using System.Text;

namespace CarLedger.Application.Shared.Text;

/// <summary>
/// Makes two texts comparable: no accents, upper case, one space between words. A plate is compared without spaces
/// or hyphens, and its letters and digits are never merged (a zero is not an O).
/// </summary>
public static class TextNormalizer
{
    public static string Normalize(string? text)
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
            if (category != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(character);
            }
        }

        string withoutAccents = builder.ToString().ToUpperInvariant();
        string[] words = withoutAccents.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        string normalized = string.Join(' ', words);

        return normalized;
    }

    public static string NormalizePlate(string? plate)
    {
        string normalized = Normalize(plate);
        string compact = normalized.Replace(" ", string.Empty).Replace("-", string.Empty);

        return compact;
    }

    /// <summary>
    /// Only the digits of a document number: "1.234.567.890" and "1234567890" are the same number.
    /// </summary>
    public static string NormalizeDocumentNumber(string? documentNumber)
    {
        if (documentNumber is null)
        {
            return string.Empty;
        }

        string digits = new(documentNumber.Where(char.IsAsciiDigit).ToArray());

        return digits;
    }
}
