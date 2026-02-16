using Domain.PaymentService.Aggregates;

namespace Application.PaymentService.Services
{
    public interface IPaymentProcessingService
    {
        Task ProcessPaymentAsync(Payment payment);
        Task CompensatePaymentAsync(Payment payment, string reason);
    }
}
