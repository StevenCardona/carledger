using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Reference;

public sealed class RegulatoryRuleConfiguration : IEntityTypeConfiguration<RegulatoryRule>
{
    public void Configure(EntityTypeBuilder<RegulatoryRule> builder)
    {
        builder.ToTable("regulatory_rules");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.RuleType).HasMaxLength(64).IsRequired();
        builder.Property(x => x.ParametersJson).HasColumnType("jsonb").IsRequired();
        builder.Property(x => x.SourceUrl).HasMaxLength(1000);
        builder.Property(x => x.SourceHash).HasMaxLength(128);
        builder.Property(x => x.ApprovedBy).HasMaxLength(200);

        builder.HasIndex(x => new { x.RuleType, x.CityId, x.ValidFrom });
        builder.HasIndex(x => new { x.RuleType, x.DepartmentId, x.ValidFrom });
        builder.HasIndex(x => new { x.VehicleClassId, x.ServiceTypeId });

        builder.HasOne(x => x.City)
            .WithMany()
            .HasForeignKey(x => x.CityId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.Department)
            .WithMany()
            .HasForeignKey(x => x.DepartmentId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.VehicleClass)
            .WithMany()
            .HasForeignKey(x => x.VehicleClassId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.ServiceType)
            .WithMany()
            .HasForeignKey(x => x.ServiceTypeId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

