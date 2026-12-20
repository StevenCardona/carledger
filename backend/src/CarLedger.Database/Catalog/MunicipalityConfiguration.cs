using CarLedger.Models.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Catalog;

internal class MunicipalityConfiguration : IEntityTypeConfiguration<Municipality>
{
    public void Configure(EntityTypeBuilder<Municipality> builder)
    {
        builder.ToTable("municipalities");
        builder.HasIndex(municipality => municipality.DaneCode).IsUnique();
        builder.Property(municipality => municipality.DaneCode).HasMaxLength(10);
        builder.Property(municipality => municipality.Name).HasMaxLength(100);
        builder.Property(municipality => municipality.NormalizedName).HasMaxLength(100);
        builder.HasOne(municipality => municipality.Department).WithMany().HasForeignKey(municipality => municipality.DepartmentId);
    }
}
