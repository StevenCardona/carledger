using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Operations;

public sealed class InsurancePolicyConfiguration : IEntityTypeConfiguration<InsurancePolicy>
{
    public void Configure(EntityTypeBuilder<InsurancePolicy> builder)
    {
        builder.ToTable("insurance_policies", table =>
        {
            table.HasCheckConstraint(
                "ck_insurance_policies_policy_type",
                "policy_type IN ('soat','all_risk','civil_liability','life','other')");
            table.HasCheckConstraint(
                "ck_insurance_policies_payment_mode",
                "payment_mode IN ('single','installments')");
            table.HasCheckConstraint(
                "ck_insurance_policies_status",
                "status IN ('active','expired','cancelled')");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.PolicyType).HasMaxLength(32).IsRequired();
        builder.Property(x => x.PolicyNumber).HasMaxLength(80);
        builder.Property(x => x.CoverageNotes).HasMaxLength(1000);
        builder.Property(x => x.PaymentMode).HasMaxLength(20).IsRequired();
        builder.Property(x => x.InstallmentAmount).HasPrecision(12, 2);
        builder.Property(x => x.Status).HasMaxLength(20).IsRequired();
        builder.OwnsRequiredMoney(x => x.PremiumTotal, "premium_total_amount", "premium_total_currency");

        builder.HasIndex(x => new { x.VehicleId, x.EndsOn });
        builder.HasIndex(x => x.InsurerProviderId);
        builder.HasIndex(x => x.CreatedByUserId);

        builder.HasOne(x => x.Vehicle)
            .WithMany()
            .HasForeignKey(x => x.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.InsurerProvider)
            .WithMany()
            .HasForeignKey(x => x.InsurerProviderId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.CreatedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
