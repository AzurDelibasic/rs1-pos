using Market.Domain.Entities.Inventory;

namespace Market.Application.Modules.Inventory.StockItems.Queries.Movements;

public sealed class ListStockMovementsQuery : BasePagedQuery<ListStockMovementsQueryDto>
{
    [JsonIgnore]
    public int StockItemId { get; set; }
    public StockMovementType? Type { get; init; }
}
