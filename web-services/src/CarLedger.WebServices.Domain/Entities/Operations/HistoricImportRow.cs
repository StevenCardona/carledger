namespace CarLedger.WebServices.Domain.Entities.Operations;

/// <summary>One preview/confirm row of a historic import.</summary>
public sealed class HistoricImportRow : AuditableEntity
{
    public Guid ImportId { get; set; }

    public HistoricImport? Import { get; set; }

    public int RowNumber { get; set; }

    public DateOnly? EventDate { get; set; }

    public string? RowType { get; set; }

    public string? ConceptCode { get; set; }

    public decimal? Amount { get; set; }

    public int? OdometerKm { get; set; }

    public decimal? Gallons { get; set; }

    public string? Description { get; set; }

    public string? ProviderName { get; set; }

    public bool IsValid { get; set; }

    public string? ErrorMessage { get; set; }

    public Guid? CreatedExpenseId { get; set; }

    public Guid? CreatedFuelLogId { get; set; }

    public Guid? CreatedIncomeId { get; set; }
}