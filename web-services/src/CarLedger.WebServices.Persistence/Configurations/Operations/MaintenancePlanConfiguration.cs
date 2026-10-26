using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Operations;

public sealed class MaintenancePlanConfiguration : IEntityTypeConfiguration<MaintenancePlan>
{
    public void Configure(EntityTypeBuilder<MaintenancePlan> builder)
    {
        builder.ToTable("maintenance_plans");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Source).HasMaxLength(40).IsRequired();
        builder.HasIndex(x => new { x.VehicleClassId, x.ModelId, x.Version });

        builder.HasOne(x => x.VehicleClass)
            .WithMany()
            .HasForeignKey(x => x.VehicleClassId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Model)
            .WithMany()
            .HasForeignKey(x => x.ModelId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(x => x.Items)
            .WithOne(x => x.Plan)
            .HasForeignKey(x => x.PlanId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
