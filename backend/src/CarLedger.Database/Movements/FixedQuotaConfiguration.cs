using CarLedger.Models.Movements;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Movements;

internal class FixedQuotaConfiguration : IEntityTypeConfiguration<FixedQuota>
{
    public void Configure(EntityTypeBuilder<FixedQuota> builder)
    {
        builder.ToTable("fixed_quotas");
        builder.HasIndex(quota => new { quota.VehicleId, quota.Status });
        builder.Property(quota => quota.CounterpartyName).HasMaxLength(150);
        builder.HasOne(quota => quota.Vehicle).WithMany().HasForeignKey(quota => quota.VehicleId);
        builder.HasOne(quota => quota.Person).WithMany().HasForeignKey(quota => quota.PersonId);
        builder.HasOne(quota => quota.ExpenseConcept).WithMany().HasForeignKey(quota => quota.ExpenseConceptId);
    }
}
