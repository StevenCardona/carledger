using CarLedger.WebServices.Domain.Entities.Operations;

namespace CarLedger.WebServices.Application.Imports.Models;

/// <summary>Per-row preview of a historic import (design B-11).</summary>
public sealed class ImportRowItem
{
    public required int RowNumber { get; init; }

    public DateOnly? Date { get; init; }

    /// <summary><c>gasto</c>, <c>tanqueo</c> or <c>ingreso</c>.</summary>
    public string? Type { get; init; }

    public string? ConceptCode { get; init; }

    public decimal? Amount { get; init; }

    public int? OdometerKm { get; init; }

    public decimal? Gallons { get; init; }

    public string? Description { get; init; }

    public string? ProviderName { get; init; }

    public required bool IsValid { get; init; }

    public string? Error { get; init; }
}

public sealed class ImportPreviewItem
{
    public required Guid Id { get; init; }

    public required Guid VehicleId { get; init; }

    public required string FileName { get; init; }

    /// <summary><c>preview</c> or <c>confirmed</c>.</summary>
    public required string Status { get; init; }

    public required int TotalRows { get; init; }

    public required int ValidRows { get; init; }

    public required int InvalidRows { get; init; }

    public required IReadOnlyList<ImportRowItem> Rows { get; init; }
}

internal static class ImportMapper
{
    public static ImportRowItem ToRowItem(HistoricImportRow row) =>
        new()
        {
            RowNumber = row.RowNumber,
            Date = row.EventDate,
            Type = row.RowType,
            ConceptCode = row.ConceptCode,
            Amount = row.Amount,
            OdometerKm = row.OdometerKm,
            Gallons = row.Gallons,
            Description = row.Description,
            ProviderName = row.ProviderName,
            IsValid = row.IsValid,
            Error = row.ErrorMessage
        };

    public static ImportPreviewItem ToPreview(HistoricImport import, IEnumerable<HistoricImportRow> rows) =>
        new()
        {
            Id = import.Id,
            VehicleId = import.VehicleId,
            FileName = import.FileName,
            Status = import.Status,
            TotalRows = import.TotalRows,
            ValidRows = import.ValidRows,
            InvalidRows = import.InvalidRows,
            Rows = rows.OrderBy(row => row.RowNumber).Select(ToRowItem).ToArray()
        };
}
