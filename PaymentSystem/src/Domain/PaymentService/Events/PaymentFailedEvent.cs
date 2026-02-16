using Domain.SharedKernel;
using MediatR;

namespace Domain.PaymentService.Events
{
    public class PaymentFailedEvent : INotification //IDomainEvent, 
    {
        public Guid PaymentId { get; }
        public string Reference { get; }
        public string Reason { get; }
        public DateTime OccurredOn { get; }

        public string ErrorMessage { get; }
        public PaymentFailedEvent(Guid paymentId, string errorMessage)
        {
            PaymentId = paymentId;
            ErrorMessage = errorMessage ?? throw new ArgumentNullException(nameof(errorMessage));
            OccurredOn = DateTime.UtcNow;
        }
 
        /*public PaymentFailedEvent(Guid paymentId, string reference, string reason)
        {
            PaymentId = paymentId;
            Reference = reference;
            Reason = reason;
            OccurredOn = DateTime.UtcNow;
        }*/
    }

}
