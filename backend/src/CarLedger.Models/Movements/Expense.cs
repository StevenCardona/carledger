using CarLedger.Models.Catalog;
using CarLedger.Models.People;
using CarLedger.Models.Shared;
using CarLedger.Models.Vehicles;

namespace CarLedger.Models.Movements;

/// <summary>
/// A one-off expense of a vehicle (KB §7.1). The category comes from the concept.
/// </summary>
public class Expense : AuditableEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public Guid ConceptId { get; set; }

    public ExpenseConcept? Concept { get; set; }

    public decimal Amount { get; set; }

    public DateOnly Date { get; set; }

    public int? Km { get; set; }

    public string? Provider { get; set; }

    /// <summary>
    /// Required when the concept asks for it ("Otro gasto").
    /// </summary>
    public string? Description { get; set; }

    public Guid? PersonId { get; set; }

    public Person? Person { get; set; }

    /// <summary>
    /// Id of the legal rule when the expense pays a legal document.
    /// </summary>
    public string? RuleId { get; set; }
}
