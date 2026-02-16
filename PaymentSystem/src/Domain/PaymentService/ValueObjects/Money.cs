using System.Text.Json.Serialization;

namespace Domain.PaymentService.ValueObjects
{
    public record Money
    {
        public decimal Amount { get; private set; }
        public string Currency { get; private set; } = string.Empty;

        // Private constructor for EF Core
        private Money() { }

        public Money(decimal amount, string currency)
        {
            if (amount < 0)
                throw new ArgumentException("Amount cannot be negative", nameof(amount));

            if (string.IsNullOrWhiteSpace(currency))
                throw new ArgumentException("Currency cannot be empty", nameof(currency));

            if (currency.Length != 3)
                throw new ArgumentException("Currency must be a 3-letter ISO code", nameof(currency));

            Amount = amount;
            Currency = currency.ToUpperInvariant();
        }

        // Copy constructor
        public Money(Money original)
        {
            Amount = original.Amount;
            Currency = original.Currency;
        }

        public static Money operator +(Money first, Money second)
        {
            if (first.Currency != second.Currency)
                throw new InvalidOperationException("Cannot add money with different currencies");

            return new Money(first.Amount + second.Amount, first.Currency);
        }


    }

}
