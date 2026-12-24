using CarLedger.Application.People;
using CarLedger.Application.People.Rules;
using CarLedger.Application.Shared.Documents;
using CarLedger.Models.People;

namespace CarLedger.Tests.People;

public class PersonDocumentTests
{
    [Fact]
    public void Licence_FillsCategoriesAndDueDates_AndReportsATypedNumberThatDiffers()
    {
        Person person = new() { FullName = "Pedro Pérez Gómez", DocumentType = IdentityDocumentType.CitizenshipCard, DocumentNumber = "1.020.304" };
        DrivingLicenceReading reading = new()
        {
            HolderName = "PEREZ GOMEZ PEDRO",
            DocumentType = "C.C.",
            DocumentNumber = "1020305",
            LicenceNumber = "76001-123",
            Categories =
            [
                new DrivingLicenceCategory { Category = "C 1", ExpiryDate = "15/03/2028" },
                new DrivingLicenceCategory { Category = "b1", ExpiryDate = "2034-03-15" },
                new DrivingLicenceCategory { Category = "Z9", ExpiryDate = "2030-01-01" }
            ]
        };

        PersonDocumentComparison comparison = ComparePersonDocument.Compare(person, PersonDocumentReadingParser.FromDrivingLicence(reading));

        DocumentDifferenceOutput difference = Assert.Single(comparison.Differences);
        Assert.Equal("documentNumber", difference.Field);
        Assert.Equal("1.020.304", difference.TypedValue);
        Assert.Null(comparison.DocumentNumberToFill);
        Assert.Equal("76001-123", comparison.LicenceNumberToFill);
        Assert.Equal(
            [("C1", new DateOnly(2028, 3, 15)), ("B1", new DateOnly(2034, 3, 15))],
            comparison.LicenceCategoriesToSet!.Select(category => (category.Category, category.ExpiryDate!.Value)));
    }

    [Fact]
    public void IdentityCard_FillsTheDocumentOfAPersonWithoutOne_AndIgnoresNameOrderAndAccents()
    {
        Person person = new() { FullName = "Pedro Perez" };
        IdentityCardReading reading = new() { DocumentNumber = "1020304", FirstNames = "PEDRO", LastNames = "PÉREZ" };

        PersonDocumentComparison comparison = ComparePersonDocument.Compare(person, PersonDocumentReadingParser.FromIdentityCard(reading));

        Assert.Empty(comparison.Differences);
        Assert.Equal("1020304", comparison.DocumentNumberToFill);
        Assert.Equal(IdentityDocumentType.CitizenshipCard, comparison.DocumentTypeToFill);
        Assert.Null(comparison.LicenceCategoriesToSet);
    }

    [Fact]
    public void Licence_ReportsANameAndCategoriesThatDiffer_ButStillSetsTheCategories()
    {
        Person person = new()
        {
            FullName = "Juan Gómez",
            LicenceNumber = "999",
            LicenceCategories = [new LicenceCategory { Category = "B1", ExpiryDate = new DateOnly(2030, 1, 1) }]
        };
        DrivingLicenceReading reading = new()
        {
            HolderName = "PEDRO PEREZ",
            LicenceNumber = "999",
            Categories = [new DrivingLicenceCategory { Category = "C1", ExpiryDate = "01/01/2029" }]
        };

        PersonDocumentComparison comparison = ComparePersonDocument.Compare(person, PersonDocumentReadingParser.FromDrivingLicence(reading));

        Assert.Equal(["fullName", "licenceCategories"], comparison.Differences.Select(difference => difference.Field));
        Assert.Null(comparison.LicenceNumberToFill);
        Assert.Equal("C1", Assert.Single(comparison.LicenceCategoriesToSet!).Category);
    }
}
