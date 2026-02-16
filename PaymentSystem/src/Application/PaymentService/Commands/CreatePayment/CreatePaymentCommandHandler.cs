using Domain.PaymentService.Aggregates;
using Domain.PaymentService.Repositories;
using Domain.PaymentService.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.PaymentService.Commands.CreatePayment
{
    public class CreatePaymentCommandHandler : IRequestHandler<CreatePaymentCommand, CreatePaymentResponse>
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly ILogger<CreatePaymentCommandHandler> _logger;
        private readonly IMediator _mediator;

        public CreatePaymentCommandHandler(
            IPaymentRepository paymentRepository,
            ILogger<CreatePaymentCommandHandler> logger,
            IMediator mediator)
        {
            _paymentRepository = paymentRepository;
            _logger = logger;
            _mediator = mediator;
        }

        public async Task<CreatePaymentResponse> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // 1. Validate request
                if (request == null)
                {
                    _logger.LogError("CreatePaymentCommand request is null");
                    throw new ArgumentNullException(nameof(request));
                }
 
                _logger.LogInformation("Creating payment for source account: {SourceAccount}", request.SourceAccount);
 
                // 2. Create money value object
                var amount = new Money(request.Amount, request.Currency);
                
                // 3. Create payment
                var payment = Payment.Create(
                    new PaymentId(Guid.NewGuid()),
                    amount,
                    request.SourceAccount,
                    request.DestinationAccount,
                    request.Method,
                    request.Reference,
                    request.Metadata);
                
                if (payment == null)
                {
                    _logger.LogError("Failed to create payment");
                    throw new InvalidOperationException("Failed to create payment");
                }
        
                _logger.LogInformation("Payment created with ID: {PaymentId}", payment.Id);
 
                // 4. Add to repository
                await _paymentRepository.AddAsync(payment);

                // 5. Save changes first to ensure payment is persisted
                await _paymentRepository.SaveChangesAsync(cancellationToken);

                // 6. Publish domain events only if payment was created successfully
                if (payment != null)
                {
                    try
                    {
                        await PublishDomainEvents(payment);
                    }
                    catch (Exception ex)
                    {
                        // Log but don't fail the operation if event publishing fails
                        _logger.LogError(ex, "Error publishing domain events for payment {PaymentId}", payment.Id);
                    }
                }
                
                _logger.LogInformation("Payment created with ID: {PaymentId}", payment.Id);

                return new CreatePaymentResponse
                {
                    PaymentId = payment.Id,
                    Reference = payment.Reference,
                    Status = payment.Status.ToString()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payment");
                throw;
            }
        }

        private async Task PublishDomainEvents(Payment payment)
        {
            var domainEvents = payment.DomainEvents.ToList();

            foreach (var domainEvent in domainEvents)
            {
                await _mediator.Publish(domainEvent);
            }
            payment.ClearDomainEvents();
        }
    }

}
