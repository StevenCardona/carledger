using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Expenses;

public sealed class MaintenanceItemConfiguration : IEntityTypeConfiguration<MaintenanceItem>
{
    public void Configure(EntityTypeBuilder<MaintenanceItem> builder)
    {
        builder.ToTable("maintenance_items");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ItemType).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(500).IsRequired();
        builder.Property(x => x.Quantity).HasPrecision(12, 3);
        builder.OwnsRequiredMoney(x => x.UnitPrice, "unit_price_amount", "unit_price_currency");
        builder.HasIndex(x => new { x.MaintenanceRecordId, x.ItemType });

        builder.HasOne(x => x.MaintenanceRecord)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.MaintenanceRecordId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

