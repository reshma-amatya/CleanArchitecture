using Domain.PaymentService.ValueObjects;
 
namespace Application.Common.Interfaces
{
    public interface IAccountServiceClient
    {
        //Task<bool> ValidateAccountAsync(string sourceAccount, string destinationAccount);
        //Task<DebitResult> ProcessDebitAsync(string accountNumber, decimal amount, string currency, string reference);

        Task<bool> HasSufficientBalanceAsync(string accountNumber, decimal amount, string currency);
        Task<decimal> GetAccountBalanceAsync(string accountNumber, string currency);
    }
 
    public class DebitResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
    }
}