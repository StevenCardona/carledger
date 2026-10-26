using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Incomes;

public sealed class IncomeScheduleConfiguration : IEntityTypeConfiguration<IncomeSchedule>
{
    public void Configure(EntityTypeBuilder<IncomeSchedule> builder)
    {
        builder.ToTable("income_schedules", table =>
        {
            table.HasCheckConstraint(
                "ck_income_schedules_frequency",
                "frequency IN ('daily','weekly','monthly')");
            table.HasCheckConstraint(
                "ck_income_schedules_status",
                "status IN ('active','stopped')");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.Frequency).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(20).IsRequired();
        builder.OwnsRequiredMoney(x => x.Amount, "amount", "currency");

        builder.HasIndex(x => new { x.VehicleId, x.Status });
        builder.HasIndex(x => x.CreatedByUserId);

        builder.HasOne(x => x.Vehicle)
            .WithMany()
            .HasForeignKey(x => x.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.CreatedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
