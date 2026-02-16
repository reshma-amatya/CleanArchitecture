using Domain.PaymentService.Aggregates;
using Domain.PaymentService.Enums;
using Domain.PaymentService.ValueObjects;

namespace Domain.PaymentService.Services
{
    public interface IPaymentOrchestrator
    {
        Task<Payment> ProcessPaymentAsync(
            Money amount,
            string sourceAccount,
            string destinationAccount,
            PaymentMethod method,
            string? reference = null,
            IDictionary<string, string>? metadata = null);
    }

}
