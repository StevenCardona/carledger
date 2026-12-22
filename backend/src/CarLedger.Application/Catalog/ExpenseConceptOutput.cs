namespace CarLedger.Application.Catalog;

public record ExpenseConceptOutput(Guid Id, string Code, string Name, bool RequiresDescription);
