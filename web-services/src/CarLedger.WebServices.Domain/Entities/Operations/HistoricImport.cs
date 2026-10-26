using CarLedger.WebServices.Domain.Constants;

namespace CarLedger.WebServices.Domain.Entities.Operations;

/// <summary>CSV/XLSX historic import job (design B-11).</summary>
public sealed class HistoricImport : AuditableEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public Guid CreatedByUserId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string Status { get; set; } = ImportStatuses.Preview;

    public int TotalRows { get; set; }

    public int ValidRows { get; set; }

    public int InvalidRows { get; set; }

    public ICollection<HistoricImportRow> Rows { get; set; } = new List<HistoricImportRow>();
}
