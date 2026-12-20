using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Text;
using CarLedger.Models.Profile;

namespace CarLedger.Application.Vehicles.Rules;

/// <summary>
/// A vehicle "in my name" needs the user's confirmed cédula and the card owner must be that person (KB §5.2).
/// </summary>
public static class CheckCardOwner
{
    public static Error? Check(bool? isInMyName, User? user, RegistrationCardReading card)
    {
        if (isInMyName != true)
        {
            return null;
        }

        string userDocument = TextNormalizer.NormalizeDocumentNumber(user?.IdentityDocumentNumber);
        if (userDocument.Length == 0)
        {
            return Error.Validation("vehicle.id_card_required", "Para registrar un vehículo a tu nombre, primero sube tu cédula.");
        }

        string ownerDocument = TextNormalizer.NormalizeDocumentNumber(card.OwnerDocumentNumber);
        if (ownerDocument != userDocument)
        {
            return Error.Validation(
                "vehicle.owner_mismatch",
                "El propietario de la tarjeta no coincide con tu cédula. Si el vehículo está a nombre de otra persona, dilo así y lo registramos igual.");
        }

        return null;
    }
}
