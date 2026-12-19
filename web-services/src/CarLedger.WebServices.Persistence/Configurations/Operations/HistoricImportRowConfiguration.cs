using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Operations;

public sealed class HistoricImportRowConfiguration : IEntityTypeConfiguration<HistoricImportRow>
{
    public void Configure(EntityTypeBuilder<HistoricImportRow> builder)
    {
        builder.ToTable("import_rows");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.RowType).HasMaxLength(20);
        builder.Property(x => x.ConceptCode).HasMaxLength(40);
        builder.Property(x => x.Amount).HasPrecision(12, 2);
        builder.Property(x => x.Gallons).HasPrecision(12, 3);
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.ProviderName).HasMaxLength(200);
        builder.Property(x => x.ErrorMessage).HasMaxLength(500);
        builder.HasIndex(x => new { x.ImportId, x.RowNumber }).IsUnique();
    }
}