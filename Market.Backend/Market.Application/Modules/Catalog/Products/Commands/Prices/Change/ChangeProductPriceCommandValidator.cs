namespace Market.Application.Modules.Catalog.Products.Commands.Prices.Change;

public sealed class ChangeProductPriceCommandValidator : AbstractValidator<ChangeProductPriceCommand>
{
    public ChangeProductPriceCommandValidator()
    {
        RuleFor(x => x.ProductId).GreaterThan(0);

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Cijena mora biti veća od 0.")
            .LessThanOrEqualTo(ProductPriceEntity.Constraints.PriceMax)
            .WithMessage($"Cijena može biti najviše {ProductPriceEntity.Constraints.PriceMax}.");
    }
}
