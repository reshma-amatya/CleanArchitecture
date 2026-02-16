using System.ComponentModel.DataAnnotations;

namespace Domain.TransPostService.Entities
{
    //TransactionItem (for double-entry bookkeeping):
    public class TransactionItem
    {
        public Guid Id { get; private set; }
        public Guid TransactionId { get; private set; }

        [Required]
        public string? AccountNumber { get; private set; }
        [Required]
        public decimal Amount { get; private set; }
        [Required]
        public string? Currency { get; private set; }
        public EntryType EntryType { get; private set; }
        public string? Description { get; private set; }

        // Navigation property
        public virtual Transaction? Transaction { get; private set; }

        private TransactionItem() { }

        public TransactionItem(
            string accountNumber,
            decimal amount,
            string currency,
            EntryType entryType,
            string description)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                throw new ArgumentException("Account number is required", nameof(accountNumber));
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than zero", nameof(amount));
            if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3)
                throw new ArgumentException("A valid 3-letter currency code is required", nameof(currency));

            Id = Guid.NewGuid();
            AccountNumber = accountNumber;
            Amount = amount;
            Currency = currency.ToUpperInvariant();
            EntryType = entryType;
            Description = description;
        }
    }

    public enum EntryType
    {
        Debit = 0,
        Credit = 1
    }

}
