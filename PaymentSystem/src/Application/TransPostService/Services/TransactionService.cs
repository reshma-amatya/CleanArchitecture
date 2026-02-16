using Application.TransPostService.DTOs;
using AutoMapper;
using Domain.TransPostService.Entities;
using Domain.TransPostService.Enums;
using Domain.TransPostService.Repositories;
using Microsoft.Extensions.Logging;

namespace Application.TransPostService.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly ILogger<TransactionService> _logger;
        private readonly IMapper _mapper;

        public TransactionService(
            ITransactionRepository transactionRepository,
            ILogger<TransactionService> logger,
            IMapper mapper)
        {
            _transactionRepository = transactionRepository ?? throw new ArgumentNullException(nameof(transactionRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<TransactionDto> PostTransactionAsync(
            string accountNumber,
            decimal amount,
            string currency,
            string reference,
            string description,
            string idempotencyKey)
        {
            if (string.IsNullOrWhiteSpace(idempotencyKey))
                throw new ArgumentException("Idempotency key is required", nameof(idempotencyKey));

            // Check for duplicate transaction using idempotency key
            var existingTransaction = await _transactionRepository.GetByIdempotencyKeyAsync(idempotencyKey);
            if (existingTransaction != null)
            {
                //return existingTransaction;
                _logger.LogInformation("Duplicate transaction detected with idempotency key: {IdempotencyKey}", idempotencyKey);
                return _mapper.Map<TransactionDto>(existingTransaction);
            }

            // Determine transaction type based on amount
            var transactionType = amount >= 0 ? TransactionType.Credit : TransactionType.Debit;


            // Create and save the transaction in pending state
            var transaction = new Transaction(
                accountNumber: accountNumber,
                amount: amount,  // Note: No Math.Abs here as it should be handled in the entity if needed
                currency: currency,
                //type: amount >= 0 ? TransactionType.Credit : TransactionType.Debit,
                reference: reference,
                description: description,
                idempotencyKey: idempotencyKey);

            try
            {
                await _transactionRepository.AddAsync(transaction);
                _logger.LogInformation("Transaction created with ID: {TransactionId}", transaction.Id);
                return _mapper.Map<TransactionDto>(transaction);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating transaction");
                throw;
            }

        }

        public async Task<TransactionDto> GetTransactionByIdAsync(Guid id)
        {
            var transaction = await _transactionRepository.GetByIdAsync(id);
            return _mapper.Map<TransactionDto>(transaction);
        }

        public async Task<IEnumerable<TransactionDto>> GetTransactionsByAccountAsync(string accountNumber)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                throw new ArgumentException("Account number is required", nameof(accountNumber));
            }

            var transactions = await _transactionRepository.GetByAccountNumberAsync(accountNumber);
            return _mapper.Map<IEnumerable<TransactionDto>>(transactions);
        }
    }

    public interface ITransactionService
    {
        Task<TransactionDto> PostTransactionAsync(
            string accountNumber,
            decimal amount,
            string currency,
            string reference,
            string description,
            string idempotencyKey);

        Task<TransactionDto> GetTransactionByIdAsync(Guid id);
        Task<IEnumerable<TransactionDto>> GetTransactionsByAccountAsync(string accountNumber);
    }

}
