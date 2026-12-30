using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Orders.Commands.Refund;

public sealed class AddOrderRefundCommandValidator : AbstractValidator<AddOrderRefundCommand>
{
    public AddOrderRefundCommandValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0);

        RuleFor(x => x.CurrencyCode)
            .NotEmpty().WithMessage("Valuta je obavezna.")
            .Must(code => PaymentEntity.Constraints.AllowedCurrencyCodes.Contains(code.Trim().ToUpperInvariant()))
            .WithMessage("Povrat je moguć samo u KM i EUR.");

        RuleFor(x => x.Method)
            .IsInEnum().WithMessage("Nepoznat način povrata.");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Razlog povrata je obavezan.")
            .MaximumLength(RefundEntity.Constraints.ReasonMaxLength)
            .WithMessage($"Razlog može imati najviše {RefundEntity.Constraints.ReasonMaxLength} znakova.");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("Odaberite barem jednu stavku za povrat.")
            .Must(items => items.Select(i => i.OrderItemId).Distinct().Count() == items.Count)
            .WithMessage("Ista stavka je navedena više puta.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.OrderItemId).GreaterThan(0);

            item.RuleFor(i => i.Quantity)
                .GreaterThan(0).WithMessage("Količina za povrat mora biti veća od 0.")
                .LessThanOrEqualTo(OrderItemEntity.Constraints.QuantityMax)
                .WithMessage($"Količina može biti najviše {OrderItemEntity.Constraints.QuantityMax}.");
        });
    }
}
