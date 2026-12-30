namespace Market.Application.Modules.Sales.Orders.Queries.ListReceipts;

public sealed class ListReceiptsQuery : BasePagedQuery<ListReceiptsQueryDto>
{
    public string? Search { get; set; }
    public DateTime? DateFromUtc { get; set; }
    public DateTime? DateToUtc { get; set; }
    public bool OnlyWithRefunds { get; set; }
}
