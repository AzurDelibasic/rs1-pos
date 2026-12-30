using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Orders.Commands.Pay;

public sealed class AddOrderPaymentCommandValidator : AbstractValidator<AddOrderPaymentCommand>
{
    public AddOrderPaymentCommandValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0);

        RuleFor(x => x.CurrencyCode)
            .NotEmpty().WithMessage("Valuta je obavezna.")
            .Must(code => PaymentEntity.Constraints.AllowedCurrencyCodes.Contains(code.Trim().ToUpperInvariant()))
            .WithMessage("Naplata je moguća samo u KM i EUR.");

        RuleFor(x => x.Method)
            .IsInEnum().WithMessage("Nepoznat način plaćanja.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Iznos mora biti veći od 0.")
            .LessThanOrEqualTo(PaymentEntity.Constraints.AmountMax)
            .WithMessage($"Iznos može biti najviše {PaymentEntity.Constraints.AmountMax}.");

        RuleFor(x => x.ReceivedAmount)
            .NotNull().WithMessage("Primljeni iznos je obavezan kod plaćanja gotovinom.")
            .Must((command, received) => received >= command.Amount).WithMessage("Primljeni iznos ne može biti manji od iznosa naplate.")
            .LessThanOrEqualTo(PaymentEntity.Constraints.AmountMax)
            .WithMessage($"Primljeni iznos može biti najviše {PaymentEntity.Constraints.AmountMax}.")
            .When(x => x.Method == PaymentMethodType.Cash);
    }
}
