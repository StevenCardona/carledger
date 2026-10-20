namespace CarLedger.WebServices.Domain.ValueObjects;

/// <summary>
/// Monetary amount with ISO-like currency code. Default currency is COP.
/// </summary>
public sealed class Money : IEquatable<Money>
{
    /// <summary>Default currency for Colombian MVP amounts.</summary>
    public const string DefaultCurrency = "COP";

    private Money()
    {
        Currency = DefaultCurrency;
    }

    /// <summary>Creates a money value with the given amount and currency.</summary>
    public Money(decimal amount, string currency = DefaultCurrency)
    {
        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new ArgumentException("Currency is required.", nameof(currency));
        }

        Amount = amount;
        Currency = currency.Trim().ToUpperInvariant();
    }

    /// <summary>Numeric amount in major units.</summary>
    public decimal Amount { get; private set; }

    /// <summary>Uppercase currency code (e.g. COP).</summary>
    public string Currency { get; private set; }

    public bool Equals(Money? other) =>
        other is not null && Amount == other.Amount && Currency == other.Currency;

    public override bool Equals(object? obj) => obj is Money other && Equals(other);

    public override int GetHashCode() => HashCode.Combine(Amount, Currency);

    public static bool operator ==(Money? left, Money? right) => Equals(left, right);

    public static bool operator !=(Money? left, Money? right) => !Equals(left, right);
}
