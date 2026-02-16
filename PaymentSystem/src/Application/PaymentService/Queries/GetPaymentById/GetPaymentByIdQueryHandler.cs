using Domain.PaymentService.Repositories;
using Domain.PaymentService.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.PaymentService.Queries.GetPaymentById
{
    public class GetPaymentByIdQueryHandler : IRequestHandler<GetPaymentByIdQuery, PaymentDetailsDto>
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly ILogger<GetPaymentByIdQueryHandler> _logger;

        public GetPaymentByIdQueryHandler(
            IPaymentRepository paymentRepository,
            ILogger<GetPaymentByIdQueryHandler> logger)
        {
            _paymentRepository = paymentRepository;
            _logger = logger;
        }

        public async Task<PaymentDetailsDto> Handle(GetPaymentByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var payment = await _paymentRepository.GetByIdAsync(new PaymentId(request.PaymentId));

                if (payment == null)
                {
                    _logger.LogWarning("Payment with ID {PaymentId} not found", request.PaymentId);
                    return null;
                }

                return new PaymentDetailsDto
                {
                    Id = payment.Id,
                    Amount = payment.Amount.Amount,
                    Currency = payment.Amount.Currency,
                    SourceAccount = payment.SourceAccount,
                    DestinationAccount = payment.DestinationAccount,
                    Method = payment.Method.ToString(),
                    Status = payment.Status.ToString(),
                    Reference = payment.Reference,
                    CreatedAt = payment.CreatedAt,
                    ProcessedAt = payment.ProcessedAt,
                    ErrorMessage = payment.ErrorMessage,
                    Metadata = payment.Metadata
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving payment with ID {PaymentId}", request.PaymentId);
                throw;
            }
        }
    }

}
