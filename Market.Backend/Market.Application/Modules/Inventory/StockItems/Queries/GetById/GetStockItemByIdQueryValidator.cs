namespace Market.Application.Modules.Inventory.StockItems.Queries.GetById;

public sealed class GetStockItemByIdQueryValidator : AbstractValidator<GetStockItemByIdQuery>
{
    public GetStockItemByIdQueryValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("Id mora biti pozitivan broj.");
    }
}
