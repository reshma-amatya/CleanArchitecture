using Domain.PaymentService.Enums;
using Domain.PaymentService.Events;
using Domain.PaymentService.ValueObjects;
using Domain.SharedKernel;

namespace Domain.PaymentService.Aggregates
{
    public class Payment : AggregateRoot
    {
        public PaymentId Id { get; private set; }
        public Money Amount { get; private set; }
        public string SourceAccount { get; private set; } = string.Empty;
        public string DestinationAccount { get; private set; } = string.Empty;
        public PaymentMethod Method { get; private set; }
        public PaymentStatus Status { get; private set; }
        public string Reference { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; }
        public DateTime? ProcessedAt { get; private set; }
        public string? ErrorMessage { get; private set; }
        //public IDictionary<string, string> Metadata { get; private set; } = new Dictionary<string, string>();

        private IDictionary<string, string> _metadata = new Dictionary<string, string>();
        public IDictionary<string, string> Metadata 
        { 
            get => _metadata; 
            private set => _metadata = value ?? new Dictionary<string, string>(); 
        }
        protected Payment() 
        {}

        /*private readonly Dictionary<string, string> _metadata = new();
        public IReadOnlyDictionary<string, string> Metadata => _metadata;

        // Private constructor for EF Core
        protected Payment() 
        { 
            // Initialize other required properties
            Amount = new Money(0, "NPR"); // Provide default currency
            SourceAccount = string.Empty;
            DestinationAccount = string.Empty;
            Reference = string.Empty;
        }*/

        //private Payment() 
        //{ 
        //    // Initialize required properties with default values
        //    Id = new PaymentId(Guid.Empty);
        //    Amount = new Money(0, string.Empty);
        //}

        public static Payment Create(
            PaymentId id,
            Money amount,
            string sourceAccount,
            string destinationAccount,
            PaymentMethod method,
            string? reference = null,
            IDictionary<string, string>? metadata = null)
        {
            ArgumentNullException.ThrowIfNull(id);
            ArgumentNullException.ThrowIfNull(amount);
            ArgumentException.ThrowIfNullOrWhiteSpace(sourceAccount, nameof(sourceAccount));
            ArgumentException.ThrowIfNullOrWhiteSpace(destinationAccount, nameof(destinationAccount));


            var payment = new Payment
            {
                Id = id,
                Amount = amount,
                SourceAccount = sourceAccount,
                DestinationAccount = destinationAccount,
                Method = method,
                Status = PaymentStatus.Pending,
                Reference = reference ?? Guid.NewGuid().ToString(),
                CreatedAt = DateTime.UtcNow,
                //Metadata = metadata != null ? new Dictionary<string, string>(metadata) : new Dictionary<string, string>()
            };

            // Add metadata if provided
            if (metadata != null)
            {
                foreach (var (key, value) in metadata)
                {
                    payment.AddMetadata(key, value);
                }
            }

            //payment.AddDomainEvent(new PaymentCreatedEvent(payment));
            payment.AddPaymentCreatedEvent();  // This will use the payment's ID
            return payment;
        }

        public void AddMetadata(string key, string value)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Metadata key cannot be empty", nameof(key));
    
            _metadata[key] = value ?? throw new ArgumentNullException(nameof(value));
        }
    
        public void RemoveMetadata(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Key cannot be empty", nameof(key));
    
            _metadata.Remove(key);
        }

        private void AddPaymentCreatedEvent()
        {
            AddDomainEvent(new PaymentCreatedEvent(Id));
        }

        public void MarkAsCompleted()
        {
            Status = PaymentStatus.Completed;
            ProcessedAt = DateTime.UtcNow;
            //AddDomainEvent(new PaymentCompletedEvent(Id, Reference));
            AddDomainEvent(new PaymentCompletedEvent(Id));
        }

        public void MarkAsFailed(string error)
        {
            Status = PaymentStatus.Failed;
            ErrorMessage = error;
            ProcessedAt = DateTime.UtcNow;
            //AddDomainEvent(new PaymentFailedEvent(Id, Reference, error));
            AddDomainEvent(new PaymentFailedEvent(Id, error));
        }


    }

}
