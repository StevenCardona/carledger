using CarLedger.Models.Movements;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Movements;

internal class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.ToTable("expenses");
        builder.HasIndex(expense => new { expense.VehicleId, expense.Date });
        builder.Property(expense => expense.Provider).HasMaxLength(150);
        builder.Property(expense => expense.Description).HasMaxLength(500);
        builder.Property(expense => expense.RuleId).HasMaxLength(100);
        builder.HasOne(expense => expense.Vehicle).WithMany().HasForeignKey(expense => expense.VehicleId);
        builder.HasOne(expense => expense.Concept).WithMany().HasForeignKey(expense => expense.ConceptId);
        builder.HasOne(expense => expense.Person).WithMany().HasForeignKey(expense => expense.PersonId);
    }
}
