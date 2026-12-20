using CarLedger.Models.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Catalog;

internal class MaintenanceTypeConfiguration : IEntityTypeConfiguration<MaintenanceType>
{
    public void Configure(EntityTypeBuilder<MaintenanceType> builder)
    {
        builder.ToTable("maintenance_types");
        builder.HasIndex(type => type.Code).IsUnique();
        builder.Property(type => type.Code).HasMaxLength(50);
        builder.Property(type => type.Name).HasMaxLength(100);
    }
}
