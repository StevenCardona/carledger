using CarLedger.Application.Shared.Text;
using CarLedger.Models.People;

namespace CarLedger.Application.People.Rules;

/// <summary>
/// Compares a person's document with what the user typed (KB §5.3). Empty fields are filled from the document;
/// a field that differs is reported and keeps the typed value. Licence categories and due dates always come from the licence.
/// Never blocks.
/// </summary>
public static class ComparePersonDocument
{
    public static PersonDocumentComparison Compare(Person person, PersonDocumentReading reading)
    {
        List<DocumentDifferenceOutput> differences = [];

        bool namesDiffer = reading.FullName is not null && !HaveSameWords(person.FullName, reading.FullName);
        if (namesDiffer)
        {
            differences.Add(new DocumentDifferenceOutput("fullName", person.FullName, reading.FullName));
        }

        IdentityDocumentType? documentTypeToFill = null;
        string? documentNumberToFill = null;
        bool hasReadNumber = TextNormalizer.NormalizeDocumentNumber(reading.DocumentNumber).Length > 0;
        if (hasReadNumber && person.DocumentNumber is null)
        {
            documentNumberToFill = reading.DocumentNumber!.Trim();
            documentTypeToFill = person.DocumentType ?? reading.DocumentType;
        }
        else if (hasReadNumber && !HaveSameDigits(person.DocumentNumber, reading.DocumentNumber))
        {
            differences.Add(new DocumentDifferenceOutput("documentNumber", person.DocumentNumber, reading.DocumentNumber));
        }

        string? licenceNumberToFill = null;
        bool hasReadLicence = !string.IsNullOrWhiteSpace(reading.LicenceNumber);
        if (hasReadLicence && person.LicenceNumber is null)
        {
            licenceNumberToFill = reading.LicenceNumber!.Trim();
        }
        else if (hasReadLicence && !HaveSameDigits(person.LicenceNumber, reading.LicenceNumber))
        {
            differences.Add(new DocumentDifferenceOutput("licenceNumber", person.LicenceNumber, reading.LicenceNumber));
        }

        List<LicenceCategory>? categoriesToSet = null;
        if (reading.LicenceCategories.Count > 0)
        {
            categoriesToSet = reading.LicenceCategories;
            List<LicenceCategory> held = person.LicenceCategories ?? [];
            string typed = Describe(held);
            string read = Describe(reading.LicenceCategories);
            bool categoriesDiffer = held.Count > 0 && typed != read;
            if (categoriesDiffer)
            {
                differences.Add(new DocumentDifferenceOutput("licenceCategories", typed, read));
            }
        }

        PersonDocumentComparison comparison = new(differences, documentTypeToFill, documentNumberToFill, licenceNumberToFill, categoriesToSet);

        return comparison;
    }

    // The ID card prints names then surnames; a licence may print surnames first: compare the words, not their order.
    private static bool HaveSameWords(string typed, string read)
    {
        List<string> typedWords = TextNormalizer.Normalize(typed).Split(' ').Order(StringComparer.Ordinal).ToList();
        List<string> readWords = TextNormalizer.Normalize(read).Split(' ').Order(StringComparer.Ordinal).ToList();

        return typedWords.SequenceEqual(readWords);
    }

    private static bool HaveSameDigits(string? typed, string? read)
    {
        string typedDigits = TextNormalizer.NormalizeDocumentNumber(typed);
        string readDigits = TextNormalizer.NormalizeDocumentNumber(read);

        return typedDigits == readDigits;
    }

    private static string Describe(IEnumerable<LicenceCategory> categories)
    {
        IEnumerable<string> parts = categories
            .OrderBy(category => category.Category, StringComparer.Ordinal)
            .Select(category => $"{category.Category} {category.ExpiryDate:yyyy-MM-dd}".Trim());
        string description = string.Join(", ", parts);

        return description;
    }
}
