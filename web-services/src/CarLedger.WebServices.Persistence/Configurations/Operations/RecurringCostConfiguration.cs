using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Operations;

public sealed class RecurringCostConfiguration : IEntityTypeConfiguration<RecurringCost>
{
    public void Configure(EntityTypeBuilder<RecurringCost> builder)
    {
        builder.ToTable("recurring_costs");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Category).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Frequency).HasMaxLength(32).IsRequired();
        builder.OwnsRequiredMoney(x => x.EstimatedAmount, "estimated_amount", "currency");
        builder.HasIndex(x => new { x.VehicleId, x.DueDate });
        builder.HasIndex(x => new { x.VehicleId, x.Category });

        builder.HasOne(x => x.Vehicle)
            .WithMany()
            .HasForeignKey(x => x.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

