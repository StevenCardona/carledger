using CarLedger.Models.Maintenance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Maintenance;

internal class MaintenanceRecordItemConfiguration : IEntityTypeConfiguration<MaintenanceRecordItem>
{
    public void Configure(EntityTypeBuilder<MaintenanceRecordItem> builder)
    {
        builder.ToTable("maintenance_record_items");
        builder.Property(item => item.OtherDescription).HasMaxLength(200);
        builder.HasOne(item => item.MaintenanceRecord).WithMany(record => record.Items).HasForeignKey(item => item.MaintenanceRecordId);
        builder.HasOne(item => item.MaintenanceType).WithMany().HasForeignKey(item => item.MaintenanceTypeId);
    }
}
