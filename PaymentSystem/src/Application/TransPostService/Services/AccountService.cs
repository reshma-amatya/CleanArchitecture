using Application.TransPostService.Interfaces;

namespace Application.TransPostService.Services
{
    public class AccountService : IAccountService
    {
        public Task<bool> HasSufficientBalanceAsync(string accountNumber, decimal amount, string currency)
        {
            // TODO: Implement actual account balance check
            // For now, return true to allow transactions
            return Task.FromResult(true);
        }

        public Task<decimal> GetAccountBalanceAsync(string accountNumber, string currency)
        {
            // TODO: Implement actual account balance check
            // For now, return true to allow transactions
            return Task.FromResult(1000.00m);
        }

    }

}
