using System.Globalization;

namespace CarLedger.Application.Shared.Text;

/// <summary>
/// A date as the AI copied it from a document (day first, as printed in Colombia, or ISO).
/// </summary>
public static class ReadDateParser
{
    private static readonly string[] Formats = ["d/M/yyyy", "dd/MM/yyyy", "d-M-yyyy", "dd-MM-yyyy", "yyyy-MM-dd", "yyyy/MM/dd", "d.M.yyyy"];

    public static DateOnly? Parse(string? text)
    {
        bool isDate = DateOnly.TryParseExact(text?.Trim(), Formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date);
        if (!isDate)
        {
            return null;
        }

        return date;
    }
}
