using Domain.PaymentService.Enums;
using MediatR;

namespace Application.PaymentService.Commands.CreatePayment
{
    public class CreatePaymentCommand : IRequest<CreatePaymentResponse>
    {
        public decimal Amount { get; set; }
        public string? Currency { get; set; }
        public string? SourceAccount { get; set; }
        public string? DestinationAccount { get; set; }
        public PaymentMethod Method { get; set; }
        public string? Reference { get; set; }
        public IDictionary<string, string> Metadata { get; set; } = new Dictionary<string, string>();
    }

    public class CreatePaymentResponse
    {
        public Guid PaymentId { get; set; }
        public string? Reference { get; set; }
        public string? Status { get; set; }
    }
}
