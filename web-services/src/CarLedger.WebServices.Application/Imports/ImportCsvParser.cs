using System.Globalization;
using System.Text;

namespace CarLedger.WebServices.Application.Imports;

/// <summary>One data record of an import file: <see cref="Number"/> is the spreadsheet row (header = 1).</summary>
internal sealed record ImportCsvRecord(int Number, IReadOnlyDictionary<string, string> Values)
{
    public string? Get(string column) =>
        Values.TryGetValue(column, out var value) && !string.IsNullOrWhiteSpace(value)
            ? value.Trim()
            : null;
}

internal sealed record ImportCsvDocument(
    IReadOnlyList<string> Headers,
    IReadOnlyList<ImportCsvRecord> Records);

/// <summary>Minimal RFC 4180 reader (quotes, <c>,</c> / <c>;</c> / tab delimiters, UTF-8 or Windows-1252).</summary>
internal static class ImportCsvParser
{
    public static ImportCsvDocument Parse(byte[] content)
    {
        var text = Decode(content);
        var delimiter = DetectDelimiter(text);
        var rows = ReadRows(text, delimiter);

        if (rows.Count == 0)
        {
            return new ImportCsvDocument([], []);
        }

        var headers = rows[0].Select(NormalizeHeader).ToArray();
        var records = new List<ImportCsvRecord>();
        for (var index = 1; index < rows.Count; index++)
        {
            var cells = rows[index];
            if (cells.All(string.IsNullOrWhiteSpace))
            {
                continue;
            }

            var values = new Dictionary<string, string>(StringComparer.Ordinal);
            for (var column = 0; column < headers.Length; column++)
            {
                if (headers[column].Length == 0 || values.ContainsKey(headers[column]))
                {
                    continue;
                }

                values[headers[column]] = column < cells.Count ? cells[column] : string.Empty;
            }

            records.Add(new ImportCsvRecord(index + 1, values));
        }

        return new ImportCsvDocument(headers, records);
    }

    public static string NormalizeHeader(string header) => ImportText.Normalize(header);

    private static string Decode(byte[] content)
    {
        var offset = content.Length >= 3 && content[0] == 0xEF && content[1] == 0xBB && content[2] == 0xBF ? 3 : 0;
        try
        {
            return new UTF8Encoding(false, throwOnInvalidBytes: true)
                .GetString(content, offset, content.Length - offset);
        }
        catch (DecoderFallbackException)
        {
            return Encoding.Latin1.GetString(content, offset, content.Length - offset);
        }
    }

    private static char DetectDelimiter(string text)
    {
        var inQuotes = false;
        var counts = new Dictionary<char, int> { [','] = 0, [';'] = 0, ['\t'] = 0 };
        foreach (var character in text)
        {
            if (character == '"')
            {
                inQuotes = !inQuotes;
            }
            else if (!inQuotes && (character == '\n' || character == '\r'))
            {
                break;
            }
            else if (!inQuotes && counts.ContainsKey(character))
            {
                counts[character]++;
            }
        }

        return counts.OrderByDescending(pair => pair.Value).First() is { Value: > 0 } best
            ? best.Key
            : ',';
    }

    private static List<List<string>> ReadRows(string text, char delimiter)
    {
        var rows = new List<List<string>>();
        var row = new List<string>();
        var cell = new StringBuilder();
        var inQuotes = false;

        for (var index = 0; index < text.Length; index++)
        {
            var character = text[index];
            if (inQuotes)
            {
                if (character == '"')
                {
                    if (index + 1 < text.Length && text[index + 1] == '"')
                    {
                        cell.Append('"');
                        index++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    cell.Append(character);
                }

                continue;
            }

            if (character == '"')
            {
                inQuotes = true;
            }
            else if (character == delimiter)
            {
                row.Add(cell.ToString());
                cell.Clear();
            }
            else if (character == '\r' || character == '\n')
            {
                if (character == '\r' && index + 1 < text.Length && text[index + 1] == '\n')
                {
                    index++;
                }

                row.Add(cell.ToString());
                cell.Clear();
                rows.Add(row);
                row = [];
            }
            else
            {
                cell.Append(character);
            }
        }

        if (cell.Length > 0 || row.Count > 0)
        {
            row.Add(cell.ToString());
            rows.Add(row);
        }

        return rows;
    }
}

/// <summary>Text and number helpers for the lenient, es-CO oriented import format.</summary>
internal static class ImportText
{
    /// <summary>Lowercase, trimmed, without diacritics.</summary>
    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var decomposed = value.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);
        foreach (var character in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(character);
            }
        }

        return builder.ToString().Normalize(NormalizationForm.FormC);
    }

    private static readonly string[] DateFormats =
    [
        "yyyy-MM-dd", "yyyy/MM/dd", "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy"
    ];

    public static bool TryParseDate(string? raw, out DateOnly value) =>
        DateOnly.TryParseExact(
            raw?.Trim(),
            DateFormats,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out value);

    /// <summary>
    /// Pesos: <c>125.520</c>, <c>125,520</c>, <c>$ 125.520,50</c> and <c>125520</c> are accepted;
    /// a single separator followed by exactly three digits is a thousands separator.
    /// </summary>
    public static bool TryParseMoney(string? raw, out decimal value)
    {
        value = 0;
        var text = Clean(raw);
        if (text is null)
        {
            return false;
        }

        var lastDot = text.LastIndexOf('.');
        var lastComma = text.LastIndexOf(',');
        string invariant;
        if (lastDot >= 0 && lastComma >= 0)
        {
            var decimalSeparator = lastDot > lastComma ? '.' : ',';
            var thousandsSeparator = decimalSeparator == '.' ? ',' : '.';
            invariant = text.Replace(thousandsSeparator.ToString(), string.Empty)
                .Replace(decimalSeparator, '.');
        }
        else if (lastDot >= 0 || lastComma >= 0)
        {
            var separator = lastDot >= 0 ? '.' : ',';
            var occurrences = text.Count(character => character == separator);
            var digitsAfter = text.Length - text.LastIndexOf(separator) - 1;
            invariant = occurrences > 1 || digitsAfter == 3
                ? text.Replace(separator.ToString(), string.Empty)
                : text.Replace(separator, '.');
        }
        else
        {
            invariant = text;
        }

        return decimal.TryParse(
            invariant,
            NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out value);
    }

    /// <summary>Gallons: <c>10.5</c> or <c>10,5</c> (the last separator is the decimal one).</summary>
    public static bool TryParseDecimal(string? raw, out decimal value)
    {
        value = 0;
        var text = Clean(raw);
        if (text is null)
        {
            return false;
        }

        var lastDot = text.LastIndexOf('.');
        var lastComma = text.LastIndexOf(',');
        var invariant = lastDot >= 0 && lastComma >= 0
            ? lastDot > lastComma
                ? text.Replace(",", string.Empty)
                : text.Replace(".", string.Empty).Replace(',', '.')
            : text.Replace(',', '.');
        return decimal.TryParse(
            invariant,
            NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out value);
    }

    /// <summary>Kilometers: separators are thousands (<c>45.230</c>, <c>45,230</c>).</summary>
    public static bool TryParseInt(string? raw, out int value)
    {
        value = 0;
        var text = Clean(raw);
        return text is not null
            && int.TryParse(
                text.Replace(".", string.Empty).Replace(",", string.Empty),
                NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out value);
    }

    private static string? Clean(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return null;
        }

        var text = raw.Trim()
            .Replace("$", string.Empty)
            .Replace("COP", string.Empty, StringComparison.OrdinalIgnoreCase)
            .Replace(" ", string.Empty)
            .Replace("\u00A0", string.Empty);
        return text.Length == 0 ? null : text;
    }
}
