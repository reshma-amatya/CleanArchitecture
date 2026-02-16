using Domain.TransPostService.Entities;

namespace Domain.TransPostService.Repositories
{
    public interface ITransactionRepository
    {
        Task<Transaction?> GetByIdAsync(Guid id);
        Task<IEnumerable<Transaction>> GetByAccountNumberAsync(string accountNumber);
        Task<Transaction?> GetByIdempotencyKeyAsync(string idempotencyKey);
        Task AddAsync(Transaction transaction);
        Task<bool> SaveChangesAsync();
    }
}
