using FluentValidation;

namespace Application.PaymentService.Commands.CreatePayment
{
    public class CreatePaymentCommandValidator : AbstractValidator<CreatePaymentCommand>
    {
        public CreatePaymentCommandValidator()
        {
            RuleFor(x => x.Amount)
                .GreaterThan(0)
                .WithMessage("Amount must be greater than 0");

            RuleFor(x => x.Currency)
                .NotEmpty()
                .Length(3)
                .WithMessage("Currency must be a valid 3-letter ISO code");

            RuleFor(x => x.SourceAccount)
                .NotEmpty()
                .WithMessage("Source account is required");

            RuleFor(x => x.DestinationAccount)
                .NotEmpty()
                .WithMessage("Destination account is required")
                .NotEqual(x => x.SourceAccount)
                .WithMessage("Source and destination accounts must be different");

            RuleFor(x => x.Method)
                .IsInEnum()
                .WithMessage("Invalid payment method");
        }
    }

}
