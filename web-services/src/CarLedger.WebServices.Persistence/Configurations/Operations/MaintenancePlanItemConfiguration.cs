using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Operations;

public sealed class MaintenancePlanItemConfiguration : IEntityTypeConfiguration<MaintenancePlanItem>
{
    public void Configure(EntityTypeBuilder<MaintenancePlanItem> builder)
    {
        builder.ToTable("maintenance_plan_items");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ConceptCode).HasMaxLength(40).IsRequired();
        builder.Property(x => x.Label).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Notes).HasMaxLength(500);
        builder.HasIndex(x => new { x.PlanId, x.ConceptCode });
    }
}
