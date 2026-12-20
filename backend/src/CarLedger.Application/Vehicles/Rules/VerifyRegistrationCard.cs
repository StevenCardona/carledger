using CarLedger.Application.Shared.Text;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Vehicles.Rules;

/// <summary>
/// Compares the form with the registration card field by field (KB §5.2). The fields in
/// <see cref="MustMatchRule.MustBeRead"/> must be read by the AI and equal; the ones in
/// <see cref="MustMatchRule.WhenRead"/> must be equal only when the card shows them. Texts are compared without
/// accents, capitals or extra spaces; a plate keeps its letters and digits apart (0 is not O).
/// </summary>
public static class VerifyRegistrationCard
{
    public static CardVerification Verify(RegistrationCardReading card, RegistrationCardForm form, MustMatchRule mustMatch)
    {
        List<CardDifference> differences = [];
        List<string> unreadFields = [];

        foreach (string field in mustMatch.MustBeRead)
        {
            string? cardValue = GetCardValue(field, card);
            if (cardValue is null)
            {
                unreadFields.Add(field);
                continue;
            }

            CompareField(field, cardValue, GetFormValue(field, form), differences);
        }

        foreach (string field in mustMatch.WhenRead)
        {
            string? cardValue = GetCardValue(field, card);
            if (cardValue is not null)
            {
                CompareField(field, cardValue, GetFormValue(field, form), differences);
            }
        }

        CardVerification verification = new(differences, unreadFields);

        return verification;
    }

    private static void CompareField(string field, string cardValue, string? formValue, List<CardDifference> differences)
    {
        bool isEqual = cardValue == formValue;
        if (!isEqual)
        {
            differences.Add(new CardDifference(field, cardValue, formValue ?? string.Empty));
        }
    }

    /// <summary>
    /// The card value of a field in comparable form, or null when the card does not show it (or it cannot be understood).
    /// </summary>
    private static string? GetCardValue(string field, RegistrationCardReading card)
    {
        switch (field)
        {
            case "plate":
                return NullWhenEmpty(TextNormalizer.NormalizePlate(card.Plate));
            case "vehicleClass":
                return NullWhenEmpty(TextNormalizer.Normalize(card.VehicleClass));
            case "service":
                return CardValueParser.ParseService(card.ServiceType)?.ToString();
            case "brand":
                return NullWhenEmpty(TextNormalizer.Normalize(card.Brand));
            case "line":
                return NullWhenEmpty(TextNormalizer.Normalize(card.Line));
            case "year":
                return CardValueParser.ParseYear(card.Model)?.ToString();
            case "displacementCc":
                return CardValueParser.ParseDisplacement(card.DisplacementCc)?.ToString();
            case "fuel":
                return CardValueParser.ParseFuel(card.Fuel)?.ToString();
            default:
                throw new InvalidOperationException($"The must-match field '{field}' is not known.");
        }
    }

    private static string? GetFormValue(string field, RegistrationCardForm form)
    {
        switch (field)
        {
            case "plate":
                return NullWhenEmpty(TextNormalizer.NormalizePlate(form.Plate));
            case "vehicleClass":
                return NullWhenEmpty(TextNormalizer.Normalize(form.VehicleClass));
            case "service":
                return form.Service?.ToString();
            case "brand":
                return NullWhenEmpty(TextNormalizer.Normalize(form.Brand));
            case "line":
                return NullWhenEmpty(TextNormalizer.Normalize(form.Line));
            case "year":
                return form.Year?.ToString();
            case "displacementCc":
                return form.DisplacementCc?.ToString();
            case "fuel":
                return form.Fuel?.ToString();
            default:
                throw new InvalidOperationException($"The must-match field '{field}' is not known.");
        }
    }

    private static string? NullWhenEmpty(string value)
    {
        if (value.Length == 0)
        {
            return null;
        }

        return value;
    }
}
