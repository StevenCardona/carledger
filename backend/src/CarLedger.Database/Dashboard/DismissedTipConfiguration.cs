using CarLedger.Models.Dashboard;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Dashboard;

public class DismissedTipConfiguration : IEntityTypeConfiguration<DismissedTip>
{
    public void Configure(EntityTypeBuilder<DismissedTip> builder)
    {
        builder.ToTable("dismissed_tips");
        builder.Property(tip => tip.TipKey).HasMaxLength(DismissedTipLimits.MaxKeyLength);
        builder.HasIndex(tip => new { tip.UserId, tip.TipKey }).IsUnique();
        builder.HasOne(tip => tip.User).WithMany().HasForeignKey(tip => tip.UserId);
    }
}
