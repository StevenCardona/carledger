using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Operations;

public sealed class PendingItemConfiguration : IEntityTypeConfiguration<PendingItem>
{
    public void Configure(EntityTypeBuilder<PendingItem> builder)
    {
        builder.ToTable("pending_items", table =>
        {
            table.HasCheckConstraint(
                "ck_pending_items_concept_code",
                "concept_code IN "
                + "('oil_change','maintenance_general','soat','tecnomecanica','vehicle_tax','insurance','other')");
            table.HasCheckConstraint(
                "ck_pending_items_status",
                "status IN ('pending','done')");
            table.HasCheckConstraint(
                "ck_pending_items_due",
                "due_date IS NOT NULL OR due_odometer_km IS NOT NULL");
            table.HasCheckConstraint(
                "ck_pending_items_other_title",
                "concept_code <> 'other' OR (title IS NOT NULL AND length(btrim(title)) > 0)");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ConceptCode).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(80);
        builder.Property(x => x.EstimatedAmount).HasPrecision(14, 2);
        builder.Property(x => x.NotifyDaysBefore).IsRequired().HasDefaultValue(30);
        builder.Property(x => x.NotifyKmBefore).IsRequired().HasDefaultValue(500);
        builder.Property(x => x.Status).HasMaxLength(10).IsRequired();

        builder.HasIndex(x => new { x.VehicleId, x.Status });
        builder.HasIndex(x => new { x.VehicleId, x.DueDate });
        builder.HasIndex(x => new { x.VehicleId, x.DueOdometerKm });
        builder.HasIndex(x => x.CompletedExpenseId);
        builder.HasIndex(x => x.PlanItemId);
        builder.HasIndex(x => x.CreatedByUserId);

        builder.HasOne(x => x.Vehicle)
            .WithMany()
            .HasForeignKey(x => x.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CompletedExpense)
            .WithMany()
            .HasForeignKey(x => x.CompletedExpenseId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.PlanItem)
            .WithMany()
            .HasForeignKey(x => x.PlanItemId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
