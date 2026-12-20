using CarLedger.Models.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Catalog;

internal class ExpenseCategoryConfiguration : IEntityTypeConfiguration<ExpenseCategory>
{
    public void Configure(EntityTypeBuilder<ExpenseCategory> builder)
    {
        builder.ToTable("expense_categories");
        builder.HasIndex(category => category.Code).IsUnique();
        builder.Property(category => category.Code).HasMaxLength(50);
        builder.Property(category => category.Name).HasMaxLength(100);
    }
}
