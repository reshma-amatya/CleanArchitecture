using MediatR;

namespace Domain.PaymentService.Events
{
    public class PaymentCompletedEvent : INotification //,IDomainEvent
    {
        public Guid PaymentId { get; }
        public string Reference { get; }
        public DateTime OccurredOn { get; }
 
        public PaymentCompletedEvent(Guid paymentId)
        {
            PaymentId = paymentId;
            OccurredOn = DateTime.UtcNow;
        }
        
        /*public PaymentCompletedEvent(Guid paymentId, string reference)
        {
            PaymentId = paymentId;
            Reference = reference;
            OccurredOn = DateTime.UtcNow;
        }*/

    }

}
