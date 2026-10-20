using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Expenses;

public sealed class MaintenanceRecordConfiguration : IEntityTypeConfiguration<MaintenanceRecord>
{
    public void Configure(EntityTypeBuilder<MaintenanceRecord> builder)
    {
        builder.ToTable("maintenance_records");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.MaintenanceType).HasMaxLength(32).IsRequired();
        builder.Property(x => x.WorkshopName).HasMaxLength(200);
        builder.Property(x => x.Notes).HasMaxLength(2000);
        builder.HasIndex(x => x.ExpenseId).IsUnique();

        builder.HasOne(x => x.Expense)
            .WithOne(x => x.MaintenanceRecord)
            .HasForeignKey<MaintenanceRecord>(x => x.ExpenseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

