using CarLedger.Models.Movements;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Movements;

internal class IncomeConfiguration : IEntityTypeConfiguration<Income>
{
    public void Configure(EntityTypeBuilder<Income> builder)
    {
        builder.ToTable("incomes");
        builder.HasIndex(income => new { income.VehicleId, income.Date });
        builder.Property(income => income.Note).HasMaxLength(500);
        builder.HasOne(income => income.Vehicle).WithMany().HasForeignKey(income => income.VehicleId);
        builder.HasOne(income => income.Person).WithMany().HasForeignKey(income => income.PersonId);
    }
}
