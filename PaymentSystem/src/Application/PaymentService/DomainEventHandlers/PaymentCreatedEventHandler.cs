using Application.PaymentService.Services;
using Domain.PaymentService.Events;
using Domain.PaymentService.Repositories;
using Domain.PaymentService.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.PaymentService.DomainEventHandlers
{
    public class PaymentCreatedEventHandler : INotificationHandler<PaymentCreatedEvent> 
    //(
    //    IPaymentProcessingService _paymentProcessingService,
    //    ILogger<PaymentCreatedEventHandler> _logger)
    {
        private readonly ILogger<PaymentCreatedEventHandler> _logger;
        private readonly IPaymentProcessingService _paymentProcessingService;
        private readonly IPaymentRepository _paymentRepository;
    
        public PaymentCreatedEventHandler(
            ILogger<PaymentCreatedEventHandler> logger,
            IPaymentProcessingService paymentProcessingService,
            IPaymentRepository paymentRepository)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _paymentProcessingService = paymentProcessingService ?? throw new ArgumentNullException(nameof(paymentProcessingService));
            _paymentRepository = paymentRepository ?? throw new ArgumentNullException(nameof(paymentRepository));
        }

        public async Task Handle(PaymentCreatedEvent notification, CancellationToken cancellationToken)
        {
            if (notification == null)
            {
                _logger.LogError("Received null PaymentCreatedEvent");
                return;
            }
    
            _logger.LogInformation(
                "Processing PaymentCreatedEvent for payment {PaymentId}", 
                notification.PaymentId);

            try
            {
                // Fetch the payment from the repository
                //var payment = await _paymentRepository.GetByIdAsync(notification.PaymentId);
                var payment = await _paymentRepository.GetByIdAsync((PaymentId)notification.PaymentId);
                if (payment == null)
                {
                    _logger.LogError("Payment {PaymentId} not found in the database", notification.PaymentId);
                    return;
                }

                await _paymentProcessingService.ProcessPaymentAsync(payment);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex, 
                    "Error processing payment {PaymentId}", 
                    notification.PaymentId);
                // The error will be handled by the PaymentProcessingService
            }
        }
    }

}
