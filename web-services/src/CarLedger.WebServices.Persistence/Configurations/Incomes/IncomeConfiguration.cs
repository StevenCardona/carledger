using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Incomes;

public sealed class IncomeConfiguration : IEntityTypeConfiguration<Income>
{
    public void Configure(EntityTypeBuilder<Income> builder)
    {
        builder.ToTable("incomes");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Period).HasMaxLength(32);
        builder.Property(x => x.Description).HasMaxLength(1000);
        builder.OwnsRequiredMoney(x => x.Amount, "amount", "currency");
        builder.HasIndex(x => new { x.VehicleId, x.EventDate });
        builder.HasIndex(x => new { x.VehicleId, x.ActivityId, x.EventDate });
        builder.HasIndex(x => x.CreatedByUserId);
        builder.HasIndex(x => new { x.ScheduleId, x.EventDate })
            .IsUnique()
            .HasFilter("schedule_id IS NOT NULL AND deleted_at IS NULL");

        builder.HasOne(x => x.Vehicle)
            .WithMany()
            .HasForeignKey(x => x.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Activity)
            .WithMany()
            .HasForeignKey(x => x.ActivityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Schedule)
            .WithMany()
            .HasForeignKey(x => x.ScheduleId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.CreatedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
