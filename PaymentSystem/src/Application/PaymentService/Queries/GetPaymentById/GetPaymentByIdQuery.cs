using MediatR;

namespace Application.PaymentService.Queries.GetPaymentById
{
    public class GetPaymentByIdQuery : IRequest<PaymentDetailsDto>
    {
        public Guid PaymentId { get; set; }
    }

    public class PaymentDetailsDto
    {
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string SourceAccount { get; set; }
        public string DestinationAccount { get; set; }
        public string Method { get; set; }
        public string Status { get; set; }
        public string Reference { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ProcessedAt { get; set; }
        public string ErrorMessage { get; set; }
        public IDictionary<string, string> Metadata { get; set; }
    }

}
