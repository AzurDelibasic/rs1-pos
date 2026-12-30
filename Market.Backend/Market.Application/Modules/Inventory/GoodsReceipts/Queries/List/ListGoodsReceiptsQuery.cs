using Market.Domain.Entities.Inventory;

namespace Market.Application.Modules.Inventory.GoodsReceipts.Queries.List;

public sealed class ListGoodsReceiptsQuery : BasePagedQuery<ListGoodsReceiptsQueryDto>
{
    public string? Search { get; init; }
    public GoodsReceiptStatus? Status { get; init; }
    public int? StockItemId { get; init; }
    public DateTime? DateFromUtc { get; init; }
    public DateTime? DateToUtc { get; init; }
}
