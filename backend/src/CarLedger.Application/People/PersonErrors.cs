using CarLedger.Application.Shared.Results;

namespace CarLedger.Application.People;

public static class PersonErrors
{
    public static Error NotFound()
    {
        Error error = Error.NotFound("person.not_found", "No encontramos a esa persona.");

        return error;
    }

    public static Error GenericLocked()
    {
        Error error = Error.Conflict("person.generic_locked", "El cliente ocasional no se puede cambiar ni inhabilitar.");

        return error;
    }

    public static Error DocumentTaken()
    {
        Error error = Error.Conflict("person.document_taken", "Ya tienes otra persona con ese documento.");

        return error;
    }

    public static Error Inactive()
    {
        Error error = Error.Validation("person.inactive", "Esa persona está inactiva. Actívala para asignarla.");

        return error;
    }

    public static Error AssignmentNotFound()
    {
        Error error = Error.NotFound("assignment.not_found", "No encontramos esa asignación.");

        return error;
    }
}
