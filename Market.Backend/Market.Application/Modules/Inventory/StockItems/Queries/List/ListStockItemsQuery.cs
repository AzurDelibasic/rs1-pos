using Market.Domain.Entities.Inventory;

namespace Market.Application.Modules.Inventory.StockItems.Queries.List;

public sealed class ListStockItemsQuery : BasePagedQuery<ListStockItemsQueryDto>
{
    public string? Search { get; init; }
    public StockUnitType? Unit { get; init; }
    public bool? OnlyActive { get; init; }
    public bool OnlyLowStock { get; init; }
}
