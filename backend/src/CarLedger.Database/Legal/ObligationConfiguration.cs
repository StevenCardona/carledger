using CarLedger.Models.Legal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Legal;

internal class ObligationConfiguration : IEntityTypeConfiguration<Obligation>
{
    public void Configure(EntityTypeBuilder<Obligation> builder)
    {
        builder.ToTable("obligations");
        builder.HasIndex(obligation => new { obligation.VehicleId, obligation.Type });
        builder.Property(obligation => obligation.RuleId).HasMaxLength(100);
        builder.HasOne(obligation => obligation.Vehicle).WithMany().HasForeignKey(obligation => obligation.VehicleId);
        builder.HasOne(obligation => obligation.Person).WithMany().HasForeignKey(obligation => obligation.PersonId);
    }
}
