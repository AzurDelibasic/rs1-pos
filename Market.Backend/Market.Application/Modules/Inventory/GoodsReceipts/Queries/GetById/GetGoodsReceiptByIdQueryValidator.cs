namespace Market.Application.Modules.Inventory.GoodsReceipts.Queries.GetById;

public sealed class GetGoodsReceiptByIdQueryValidator : AbstractValidator<GetGoodsReceiptByIdQuery>
{
    public GetGoodsReceiptByIdQueryValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("Id mora biti pozitivan broj.");
    }
}
