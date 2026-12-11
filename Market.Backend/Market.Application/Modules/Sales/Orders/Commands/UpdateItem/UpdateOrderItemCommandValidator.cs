using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Orders.Commands.UpdateItem;

public sealed class UpdateOrderItemCommandValidator : AbstractValidator<UpdateOrderItemCommand>
{
    public UpdateOrderItemCommandValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0);
        RuleFor(x => x.ItemId).GreaterThan(0);

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Količina mora biti veća od 0.")
            .LessThanOrEqualTo(OrderItemEntity.Constraints.QuantityMax)
            .WithMessage($"Količina može biti najviše {OrderItemEntity.Constraints.QuantityMax}.");
    }
}
