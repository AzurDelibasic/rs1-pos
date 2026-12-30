using Market.Domain.Entities.Inventory;

namespace Market.Application.Modules.Inventory.StockItems.Queries.GetById;

public sealed class GetStockItemByIdQueryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required StockUnitType Unit { get; init; }
    public required decimal Quantity { get; init; }
    public required decimal MinQuantity { get; init; }
    public required bool AllowNegative { get; init; }
    public required bool IsActive { get; init; }
}
