using Domain.PaymentService.Aggregates;
using Domain.PaymentService.Repositories;
using Microsoft.Extensions.Logging;
using Application.Common.Interfaces;

namespace Application.PaymentService.Services
{
    public class PaymentProcessingService : IPaymentProcessingService
    {
        private readonly IAccountServiceClient _accountService;
        private readonly IPaymentRepository _paymentRepository;
        private readonly ILogger<PaymentProcessingService> _logger;

        public PaymentProcessingService(
            IAccountServiceClient accountService,
            IPaymentRepository paymentRepository,
            ILogger<PaymentProcessingService> logger)
        {
            _accountService = accountService;
            _paymentRepository = paymentRepository;
            _logger = logger;
        }

        public async Task ProcessPaymentAsync(Payment payment)
        {
            try
            {
                /*// 1. Validate account
                var accountValid = await _accountService.ValidateAccountAsync(
                    payment.SourceAccount,
                    payment.DestinationAccount);

                if (!accountValid)
                {
                    throw new InvalidOperationException("Account validation failed");
                }

                // 2. Process debit
                var debitResult = await _accountService.ProcessDebitAsync(
                    payment.SourceAccount,
                    payment.Amount.Amount,
                    payment.Amount.Currency,
                    payment.Reference);

                if (!debitResult.Success)
                {
                    throw new InvalidOperationException($"Debit failed: {debitResult.ErrorMessage}");
                }*/

                // Add null check at the start
                if (payment == null)
                {
                    throw new ArgumentNullException(nameof(payment), "Payment cannot be null");
                }

                try
                {
                    _logger.LogInformation("Starting payment processing for payment {PaymentId}", payment.Id);
 
                    // Validate payment amount
                    if (payment.Amount == null || payment.Amount.Amount <= 0)
                    {
                        throw new InvalidOperationException("Invalid payment amount");
                    }

                    // 1. Check if source account has sufficient balance
                    var hasBalance = await _accountService.HasSufficientBalanceAsync(
                        payment.SourceAccount,
                        payment.Amount.Amount,
                        payment.Amount.Currency);
            
                    if (!hasBalance)
                    {
                        throw new InvalidOperationException("Insufficient balance in source account");
                    }
            
                    // 2. Get current balance (if needed)
                    var currentBalance = await _accountService.GetAccountBalanceAsync(
                        payment.SourceAccount,
                        payment.Amount.Currency);
            
                    _logger.LogInformation("Current balance for account {AccountNumber}: {Balance} {Currency}", 
                        payment.SourceAccount, currentBalance, payment.Amount.Currency);
            
                    // 3. Mark payment as completed
                    payment.MarkAsCompleted();
                    await _paymentRepository.UpdateAsync(payment);

                    _logger.LogInformation("Payment {PaymentId} processed successfully", payment.Id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing payment {PaymentId}", payment.Id);
                    await CompensatePaymentAsync(payment, ex.Message);
                    throw;
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment {PaymentId}", payment.Id);
                await CompensatePaymentAsync(payment, ex.Message);
                throw;
            }
        }

        public async Task CompensatePaymentAsync(Payment payment, string reason)
        {
            try
            {
                payment.MarkAsFailed(reason);
                await _paymentRepository.UpdateAsync(payment);

                // TODO: Implement compensation logic (e.g., reverse transactions)
                _logger.LogWarning("Payment {PaymentId} compensation triggered: {Reason}", payment.Id, reason);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error compensating payment {PaymentId}", payment.Id);
                throw;
            }
        }
    }

}
