namespace Application.TransPostService.DTOs
{
    public class TransactionDto
    {
        public Guid Id { get; set; }
        public string? AccountNumber { get; set; }
        public decimal Amount { get; set; }
        public string? Currency { get; set; }
        public string? Type { get; set; } // This will be "Credit" or "Debit"
        public string? Reference { get; set; }
        public string? Description { get; set; }
        public DateTime Timestamp { get; set; }
        public string? IdempotencyKey { get; set; } = string.Empty;
        public string? Status { get; set; }
        public string? StatusMessage { get; set; }
    }
}
