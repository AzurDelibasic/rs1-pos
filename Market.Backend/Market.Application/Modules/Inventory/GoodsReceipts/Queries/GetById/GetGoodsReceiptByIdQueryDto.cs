using Market.Domain.Entities.Inventory;

namespace Market.Application.Modules.Inventory.GoodsReceipts.Queries.GetById;

public sealed class GetGoodsReceiptByIdQueryDto
{
    public required int Id { get; init; }
    public required string Number { get; init; }
    public required string SupplierName { get; init; }
    public string? SupplierDocumentNumber { get; init; }
    public required DateTime ReceivedAtUtc { get; init; }
    public string? Note { get; init; }
    public required GoodsReceiptStatus Status { get; init; }
    public required decimal TotalAmount { get; init; }
    public string? CreatedByName { get; init; }
    public DateTime? PostedAtUtc { get; init; }
    public string? PostedByName { get; init; }
    public required List<GetGoodsReceiptByIdQueryDtoItem> Items { get; init; }
}

public sealed class GetGoodsReceiptByIdQueryDtoItem
{
    public required int Id { get; init; }
    public required int StockItemId { get; init; }
    public required string StockItemName { get; init; }
    public required StockUnitType Unit { get; init; }
    public required decimal Quantity { get; init; }
    public required decimal UnitPrice { get; init; }
    public required decimal LineTotal { get; init; }
}
