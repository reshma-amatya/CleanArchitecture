using Application.PaymentService.Commands.CreatePayment;
using Application.PaymentService.Queries.GetPaymentById;
using Application.PaymentService.Services;
using Domain.PaymentService.Repositories;
using Domain.PaymentService.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IPaymentProcessingService _paymentService;
        private readonly IPaymentRepository _paymentRepository;
    
        public PaymentsController(
            IMediator mediator,
            IPaymentProcessingService paymentService,
            IPaymentRepository paymentRepository)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
            _paymentService = paymentService ?? throw new ArgumentNullException(nameof(paymentService));
            _paymentRepository = paymentRepository ?? throw new ArgumentNullException(nameof(paymentRepository));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CreatePaymentResponse>> CreatePayment(
            [FromBody] CreatePaymentCommand command)
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(
                nameof(GetPayment),
                new { paymentId = result.PaymentId, version = "1" },
                result);
        }

        [HttpGet("{paymentId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PaymentDetailsDto>> GetPayment(Guid paymentId)
        {
            var query = new GetPaymentByIdQuery { PaymentId = paymentId };
            var result = await _mediator.Send(query);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        
        [HttpPost("process/{paymentId}")]
        public async Task<IActionResult> ProcessPayment(Guid paymentId)
        {
            // Convert the Guid to PaymentId
            var paymentIdObj = new PaymentId(paymentId);

            // 1. Get the payment
            var payment = await _paymentRepository.GetByIdAsync(paymentIdObj);
            if (payment == null)
            {
                return NotFound($"Payment with ID {paymentId} not found");
            }
    
            try
            {
                // 2. Process the payment
                await _paymentService.ProcessPaymentAsync(payment);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error processing payment: {ex.Message}");
            }
        }

    }
}
