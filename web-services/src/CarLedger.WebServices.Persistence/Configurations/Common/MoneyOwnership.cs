using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Linq.Expressions;
using CarLedger.WebServices.Domain.ValueObjects;

namespace CarLedger.WebServices.Persistence.Configurations.Common;

internal static class MoneyOwnership
{
    public static void OwnsMoney<TEntity>(
        this EntityTypeBuilder<TEntity> builder,
        Expression<Func<TEntity, Money?>> navigation,
        string amountColumn,
        string currencyColumn)
        where TEntity : class
    {
        builder.OwnsOne(navigation, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName(amountColumn)
                .HasPrecision(18, 2);

            money.Property(m => m.Currency)
                .HasColumnName(currencyColumn)
                .HasMaxLength(3);
        });
    }

    public static void OwnsRequiredMoney<TEntity>(
        this EntityTypeBuilder<TEntity> builder,
        Expression<Func<TEntity, Money?>> navigation,
        string amountColumn,
        string currencyColumn)
        where TEntity : class
    {
        builder.OwnsOne(navigation, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName(amountColumn)
                .HasPrecision(18, 2)
                .IsRequired();

            money.Property(m => m.Currency)
                .HasColumnName(currencyColumn)
                .HasMaxLength(3)
                .IsRequired();
        });
        builder.Navigation(navigation).IsRequired();
    }
}

