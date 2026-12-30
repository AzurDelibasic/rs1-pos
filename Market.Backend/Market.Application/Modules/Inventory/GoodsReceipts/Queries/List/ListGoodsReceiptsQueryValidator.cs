namespace Market.Application.Modules.Inventory.GoodsReceipts.Queries.List;

public sealed class ListGoodsReceiptsQueryValidator : AbstractValidator<ListGoodsReceiptsQuery>
{
    public ListGoodsReceiptsQueryValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum().When(x => x.Status is not null)
            .WithMessage("Status prijema nije ispravan.");

        RuleFor(x => x.DateToUtc)
            .GreaterThanOrEqualTo(x => x.DateFromUtc)
            .When(x => x.DateFromUtc is not null && x.DateToUtc is not null)
            .WithMessage("Datum do ne može biti prije datuma od.");
    }
}
