using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles.Rules;
using CarLedger.Database.Shared.Security;
using CarLedger.Models.People;

namespace CarLedger.Application.People;

/// <summary>
/// Checks a <see cref="PersonInput"/> and copies it onto a person. Shared by create and edit.
/// </summary>
public static class PersonFields
{
    private const int MaxNameLength = 200;
    private const int MaxDocumentLength = 30;
    private const int MaxPhoneLength = 30;
    private const int MaxNoteLength = 500;

    public static Error? Validate(PersonInput input)
    {
        string fullName = input.FullName?.Trim() ?? string.Empty;
        if (fullName.Length == 0)
        {
            return Error.Validation("person.name_required", "Escribe el nombre de la persona.", new { field = "fullName" });
        }

        if (fullName.Length > MaxNameLength)
        {
            return Error.Validation("person.name_too_long", "El nombre es demasiado largo.", new { field = "fullName" });
        }

        string documentNumber = input.DocumentNumber?.Trim() ?? string.Empty;
        bool hasHalfDocument = (documentNumber.Length > 0) != (input.DocumentType is not null);
        if (hasHalfDocument)
        {
            return Error.Validation("person.document_incomplete", "Escribe el tipo y el número del documento, o ninguno.", new { field = "documentNumber" });
        }

        bool isTooLong = documentNumber.Length > MaxDocumentLength
            || (input.LicenceNumber?.Trim().Length ?? 0) > MaxDocumentLength
            || (input.Phone?.Trim().Length ?? 0) > MaxPhoneLength
            || (input.Note?.Trim().Length ?? 0) > MaxNoteLength;
        if (isTooLong)
        {
            return Error.Validation("person.field_too_long", "Uno de los datos es demasiado largo.");
        }

        foreach (LicenceCategoryInput category in input.LicenceCategories ?? [])
        {
            string code = category.Category?.Trim().ToUpperInvariant() ?? string.Empty;
            if (!LicenceCategoryCodes.All.Contains(code))
            {
                return Error.Validation("person.invalid_licence_category", "Esa categoría de licencia no existe.", new { field = "licenceCategories" });
            }
        }

        return null;
    }

    public static void CopyTo(PersonInput input, Person person, DataProtector protector)
    {
        person.FullName = input.FullName!.Trim();
        person.DocumentType = input.DocumentType;
        person.DocumentNumber = Clean(input.DocumentNumber);
        person.DocumentNumberHash = person.DocumentNumber is null ? null : protector.ComputeBlindIndex(person.DocumentNumber);
        person.Phone = Clean(input.Phone);
        person.Role = input.Role;
        person.LicenceNumber = Clean(input.LicenceNumber);
        person.Note = Clean(input.Note);
        person.LicenceCategories = (input.LicenceCategories ?? [])
            .Select(category => new LicenceCategory { Category = category.Category!.Trim().ToUpperInvariant(), ExpiryDate = category.ExpiryDate })
            .DistinctBy(category => category.Category)
            .ToList();
    }

    private static string? Clean(string? value)
    {
        string trimmed = value?.Trim() ?? string.Empty;
        if (trimmed.Length == 0)
        {
            return null;
        }

        return trimmed;
    }
}
