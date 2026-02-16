using Domain.PaymentService.Aggregates;
using Domain.PaymentService.ValueObjects;
using MediatR;

namespace Domain.PaymentService.Events
{
    public class PaymentCreatedEvent : INotification //IDomainEvent, 
    {
        public Guid PaymentId { get; }
        public string Reference { get; }
        public Payment Payment { get; }  
        public DateTime OccurredOn { get; }
 
        /*public PaymentCreatedEvent(Payment payment)
        {
            PaymentId = payment.Id;
            Reference = payment.Reference;
            Payment = payment;  // Store the entire payment
            OccurredOn = DateTime.UtcNow;
        }*/

        public PaymentCreatedEvent(Guid paymentId)
        {
            PaymentId = paymentId;
            OccurredOn = DateTime.UtcNow;
        }

    }

}
