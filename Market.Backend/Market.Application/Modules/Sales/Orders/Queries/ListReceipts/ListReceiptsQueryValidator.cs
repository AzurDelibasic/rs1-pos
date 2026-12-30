namespace Market.Application.Modules.Sales.Orders.Queries.ListReceipts;

public sealed class ListReceiptsQueryValidator : AbstractValidator<ListReceiptsQuery>
{
    public ListReceiptsQueryValidator()
    {
        RuleFor(x => x.DateToUtc)
            .GreaterThanOrEqualTo(x => x.DateFromUtc)
            .When(x => x.DateFromUtc is not null && x.DateToUtc is not null)
            .WithMessage("Datum do ne može biti prije datuma od.");
    }
}
