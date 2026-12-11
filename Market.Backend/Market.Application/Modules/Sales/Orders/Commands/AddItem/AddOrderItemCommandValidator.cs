using Market.Domain.Entities.Sales;

namespace Market.Application.Modules.Sales.Orders.Commands.AddItem;

public sealed class AddOrderItemCommandValidator : AbstractValidator<AddOrderItemCommand>
{
    public AddOrderItemCommandValidator()
    {
        RuleFor(x => x.TableId).GreaterThan(0);

        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("Artikal je obavezan.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Količina mora biti veća od 0.")
            .LessThanOrEqualTo(OrderItemEntity.Constraints.QuantityMax)
            .WithMessage($"Količina može biti najviše {OrderItemEntity.Constraints.QuantityMax}.");
    }
}
