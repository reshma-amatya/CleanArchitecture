using Domain.TransPostService.Entities;

namespace Domain.TransPostService.Events
{
    public class TransactionCreatedEvent : IDomainEvent
    {
        public Transaction Transaction { get; }
        public DateTime OccurredOn { get; } = DateTime.UtcNow;

        public TransactionCreatedEvent(Transaction transaction)
        {
            Transaction = transaction ?? throw new ArgumentNullException(nameof(transaction));
        }
    }

    public class TransactionCompletedEvent : IDomainEvent
    {
        public Transaction Transaction { get; }
        public DateTime OccurredOn { get; } = DateTime.UtcNow;

        public TransactionCompletedEvent(Transaction transaction)
        {
            Transaction = transaction ?? throw new ArgumentNullException(nameof(transaction));
        }
    }

    public class TransactionFailedEvent : IDomainEvent
    {
        public Transaction Transaction { get; }

        public DateTime FailedOn { get; } = DateTime.UtcNow;
        public string? Reason { get; }  // Make nullable

        public TransactionFailedEvent(Transaction transaction, string? reason)
        {
            //Transaction = transaction ?? throw new ArgumentNullException(nameof(transaction));
            Transaction = transaction;
            Reason = reason ?? "Unknown error";  // Provide default
        }

    }

}
