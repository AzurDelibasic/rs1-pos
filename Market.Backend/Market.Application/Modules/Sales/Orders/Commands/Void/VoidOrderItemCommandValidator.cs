using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Orders.Commands.Void;

public sealed class VoidOrderItemCommandValidator : AbstractValidator<VoidOrderItemCommand>
{
    public VoidOrderItemCommandValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0);

        RuleFor(x => x.ItemId).GreaterThan(0);

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Količina za storno mora biti veća od 0.")
            .LessThanOrEqualTo(OrderItemEntity.Constraints.QuantityMax)
            .WithMessage($"Količina može biti najviše {OrderItemEntity.Constraints.QuantityMax}.");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Razlog storna je obavezan.")
            .MaximumLength(OrderItemEntity.Constraints.CancelReasonMaxLength)
            .WithMessage($"Razlog može imati najviše {OrderItemEntity.Constraints.CancelReasonMaxLength} znakova.");
    }
}
