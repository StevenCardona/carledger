using CarLedger.Models.Maintenance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Maintenance;

internal class MaintenanceRecordConfiguration : IEntityTypeConfiguration<MaintenanceRecord>
{
    public void Configure(EntityTypeBuilder<MaintenanceRecord> builder)
    {
        builder.ToTable("maintenance_records");
        builder.HasIndex(record => new { record.VehicleId, record.Date });
        builder.Property(record => record.DurationHours).HasPrecision(6, 2);
        builder.Property(record => record.Note).HasMaxLength(500);
        builder.HasOne(record => record.Vehicle).WithMany().HasForeignKey(record => record.VehicleId);
        builder.HasOne(record => record.Workshop).WithMany().HasForeignKey(record => record.WorkshopId);
    }
}
