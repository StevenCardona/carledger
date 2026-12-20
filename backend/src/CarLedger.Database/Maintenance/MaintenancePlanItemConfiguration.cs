using CarLedger.Models.Maintenance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Maintenance;

internal class MaintenancePlanItemConfiguration : IEntityTypeConfiguration<MaintenancePlanItem>
{
    public void Configure(EntityTypeBuilder<MaintenancePlanItem> builder)
    {
        builder.ToTable("maintenance_plan_items");
        builder.HasIndex(item => new { item.VehicleId, item.MaintenanceTypeId })
            .IsUnique()
            .HasFilter("deleted_at IS NULL");
        builder.HasOne(item => item.Vehicle).WithMany().HasForeignKey(item => item.VehicleId);
        builder.HasOne(item => item.MaintenanceType).WithMany().HasForeignKey(item => item.MaintenanceTypeId);
    }
}
