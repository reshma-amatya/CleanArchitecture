using Domain.TransPostService.Enums;
using Domain.TransPostService.Events;


namespace Domain.TransPostService.Entities
{
    /// <summary>
    /// Represents a financial transaction in the system.
    /// Follows immutable pattern - once created, transaction properties cannot be changed.
    /// </summary>
    public class Transaction
    {
        //// Domain Events
        private readonly List<IDomainEvent> _domainEvents = new();
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        // Properties
        public Guid Id { get; private set; }
        public string AccountNumber { get; private set; } = string.Empty;
        public decimal Amount { get; private set; }
        public string Currency { get; private set; } = string.Empty.ToString();
        public TransactionType Type { get; private set; }
        public string Reference { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public DateTime Timestamp { get; private set; }
        public string IdempotencyKey { get; private set; } = string.Empty;
        public TransactionStatus Status { get; private set; }
        public string StatusMessage { get; private set; } = string.Empty;

        //public DateTime? ProcessedDate { get; private set; }
        //public string ProcessedBy { get; private set; }
        //public string CorrelationId { get; private set; }

        // Navigation properties
        public virtual ICollection<TransactionItem> Items { get; private set; } = new List<TransactionItem>();

        // EF Core constructor
        protected Transaction() { }

        public Transaction(
            string accountNumber,
            decimal amount,
            string currency,
            string reference,
            string description,
            string idempotencyKey) //,string correlationId = null, string processedBy = "system"
        {
            ValidateInput(accountNumber, amount, currency, idempotencyKey);

            Id = Guid.NewGuid();
            AccountNumber = accountNumber;
            Amount = amount;
            Currency = currency.ToUpperInvariant();
            Type = amount >= 0 ? TransactionType.Credit : TransactionType.Debit;
            Reference = reference;
            Description = description;
            Timestamp = DateTime.UtcNow;
            IdempotencyKey = idempotencyKey;
            Status = TransactionStatus.Pending;
            //CorrelationId = correlationId ?? Guid.NewGuid().ToString();
            //ProcessedBy = processedBy;

            _domainEvents.Add(new TransactionCreatedEvent(this));
        }

        // Business methods
        public void MarkAsCompleted(string processedBy = "system")
        {
            if (Status != TransactionStatus.Pending)
                throw new InvalidOperationException("Only pending transactions can be marked as completed.");

            Status = TransactionStatus.Completed;
            StatusMessage = "Transaction completed successfully";
            //ProcessedDate = DateTime.UtcNow;
            //ProcessedBy = processedBy;

            _domainEvents.Add(new TransactionCompletedEvent(this));
        }

        public void MarkAsFailed(string reason, string processedBy = "system")
        {
            if (Status != TransactionStatus.Pending)
                throw new InvalidOperationException("Only pending transactions can be marked as failed.");

            Status = TransactionStatus.Failed;
            StatusMessage = reason ?? "Transaction failed";
            //ProcessedDate = DateTime.UtcNow;
            //ProcessedBy = processedBy;

            _domainEvents.Add(new TransactionFailedEvent(this, reason));
        }

        public void AddTransactionItem(TransactionItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (Status != TransactionStatus.Pending)
                throw new InvalidOperationException("Cannot add items to a completed or failed transaction.");

            Items.Add(item);
        }

        // Helper methods
        private static void ValidateInput(
            string accountNumber,
            decimal amount,
            string currency,
            string idempotencyKey)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                throw new ArgumentException("Account number is required", nameof(accountNumber));
            if (amount == 0)
                throw new ArgumentException("Amount cannot be zero", nameof(amount));
            if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3)
                throw new ArgumentException("A valid 3-letter currency code is required", nameof(currency));
            if (string.IsNullOrWhiteSpace(idempotencyKey))
                throw new ArgumentException("Idempotency key is required", nameof(idempotencyKey));
        }

        // Domain event management
        public void ClearDomainEvents() => _domainEvents.Clear();
    }


}
