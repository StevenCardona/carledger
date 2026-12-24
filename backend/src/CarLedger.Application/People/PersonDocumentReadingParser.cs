using CarLedger.Application.Shared.Documents;
using CarLedger.Application.Shared.Text;
using CarLedger.Application.Vehicles.Rules;
using CarLedger.Models.People;

namespace CarLedger.Application.People;

/// <summary>
/// Turns what the AI copied from a person's ID card or licence into typed values.
/// </summary>
public static class PersonDocumentReadingParser
{
    public static PersonDocumentReading FromIdentityCard(IdentityCardReading reading)
    {
        string fullName = $"{reading.FirstNames} {reading.LastNames}".Trim();
        PersonDocumentReading parsed = new(
            fullName.Length == 0 ? null : fullName,
            IdentityDocumentType.CitizenshipCard,
            reading.DocumentNumber,
            null,
            []);

        return parsed;
    }

    public static PersonDocumentReading FromDrivingLicence(DrivingLicenceReading reading)
    {
        List<LicenceCategory> categories = [];
        foreach (DrivingLicenceCategory readCategory in reading.Categories)
        {
            string code = new((readCategory.Category ?? string.Empty).Where(char.IsLetterOrDigit).ToArray());
            code = code.ToUpperInvariant();
            bool isKnown = LicenceCategoryCodes.All.Contains(code);
            bool isRepeated = categories.Any(category => category.Category == code);
            if (isKnown && !isRepeated)
            {
                categories.Add(new LicenceCategory { Category = code, ExpiryDate = ReadDateParser.Parse(readCategory.ExpiryDate) });
            }
        }

        PersonDocumentReading parsed = new(
            string.IsNullOrWhiteSpace(reading.HolderName) ? null : reading.HolderName.Trim(),
            ParseDocumentType(reading.DocumentType),
            reading.DocumentNumber,
            reading.LicenceNumber,
            categories);

        return parsed;
    }

    private static IdentityDocumentType? ParseDocumentType(string? text)
    {
        string letters = new(TextNormalizer.Normalize(text).Where(char.IsLetter).ToArray());
        IdentityDocumentType? type = letters switch
        {
            "CC" => IdentityDocumentType.CitizenshipCard,
            "CE" => IdentityDocumentType.ForeignerCard,
            "PA" or "PASAPORTE" => IdentityDocumentType.Passport,
            "NIT" => IdentityDocumentType.TaxId,
            _ => null
        };

        return type;
    }
}
