using Domain.PaymentService.Aggregates;
using Domain.PaymentService.ValueObjects;
 
namespace Domain.PaymentService.Repositories
{
    public interface IPaymentRepository
    {
        //Task<Payment> GetByIdAsync(PaymentId id);
        Task<Payment> GetByIdAsync(PaymentId id, CancellationToken cancellationToken = default);
        Task<Payment> GetByReferenceAsync(string reference);
        Task AddAsync(Payment payment);
        Task UpdateAsync(Payment payment);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}