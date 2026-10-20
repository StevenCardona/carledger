using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Expenses;

public sealed class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.ToTable("expenses");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Description).HasMaxLength(1000);
        builder.Property(x => x.ProviderName).HasMaxLength(200);
        builder.Property(x => x.PaymentMethod).HasMaxLength(64);
        builder.OwnsRequiredMoney(x => x.Amount, "amount", "currency");

        builder.HasIndex(x => new { x.VehicleId, x.EventDate });
        builder.HasIndex(x => new { x.VehicleId, x.CategoryId, x.EventDate });
        builder.HasIndex(x => x.AttachmentId);

        builder.HasOne(x => x.Vehicle)
            .WithMany()
            .HasForeignKey(x => x.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Category)
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Attachment)
            .WithMany()
            .HasForeignKey(x => x.AttachmentId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

