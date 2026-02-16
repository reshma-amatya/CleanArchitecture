namespace Application.TransPostService.Interfaces
{
    public interface IAccountService
    {
        /// <summary>
        /// Validates if an account has sufficient balance for a transaction
        /// </summary>
        /// <param name="accountNumber">The account number to check</param>
        /// <param name="amount">The amount to check against the balance</param>
        /// <param name="currency">The currency of the amount</param>
        /// <returns>True if the account has sufficient balance, false otherwise</returns>
        Task<bool> HasSufficientBalanceAsync(string accountNumber, decimal amount, string currency);

        /// <summary>
        /// Gets the current balance of an account
        /// </summary>
        Task<decimal> GetAccountBalanceAsync(string accountNumber, string currency);
    }
}
