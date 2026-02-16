using Domain.PaymentService.Aggregates;
using Domain.PaymentService.Repositories;
using Domain.PaymentService.ValueObjects;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories.PaymentService
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PaymentRepository> _logger;

        public PaymentRepository(
        ApplicationDbContext context,
        ILogger<PaymentRepository> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        //public PaymentRepository(ApplicationDbContext context)
        //{
        //    _context = context;
        //}

        //public async Task<Payment?> GetByIdAsync(PaymentId id)
        //{
        //    return await _context.Payments
        //        .FirstOrDefaultAsync(p => p.Id == id);
        //}

        public async Task<Payment> GetByIdAsync(PaymentId id, CancellationToken cancellationToken = default)
        {
            if (id == null)
            {
                _logger.LogError("Payment ID cannot be null");
                throw new ArgumentNullException(nameof(id));
            }
    
            try
            {
                var payment = await _context.Payments
                    .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    
                if (payment == null)
                {
                    _logger.LogWarning("Payment with ID {PaymentId} not found", id);
                    return null;
                }
    
                return payment;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving payment with ID {PaymentId}", id);
                throw; // Re-throw to let the caller handle it
            }
        }

        public async Task<Payment?> GetByReferenceAsync(string reference)
        {
            return await _context.Payments
                .FirstOrDefaultAsync(p => p.Reference == reference);
        }

        public async Task AddAsync(Payment payment)
        {
            await _context.Payments.AddAsync(payment);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Payment payment)
        {
            _context.Payments.Update(payment);
            await _context.SaveChangesAsync();
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

    }
}
