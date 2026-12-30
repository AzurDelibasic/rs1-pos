using Market.Domain.Entities.Inventory;

namespace Market.Application.Modules.Inventory.StockItems.Queries.Movements;

public sealed class ListStockMovementsQueryDto
{
    public required int Id { get; init; }
    public required StockMovementType Type { get; init; }
    public required decimal Quantity { get; init; }
    public required decimal QuantityAfter { get; init; }
    public int? OrderId { get; init; }
    public string? OrderReference { get; init; }
    public int? GoodsReceiptId { get; init; }
    public string? GoodsReceiptNumber { get; init; }
    public string? UserName { get; init; }
    public string? Note { get; init; }
    public required DateTime OccurredAtUtc { get; init; }
}
