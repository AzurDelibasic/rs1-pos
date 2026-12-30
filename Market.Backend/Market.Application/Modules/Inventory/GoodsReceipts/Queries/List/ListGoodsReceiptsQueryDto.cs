using Market.Domain.Entities.Inventory;

namespace Market.Application.Modules.Inventory.GoodsReceipts.Queries.List;

public sealed class ListGoodsReceiptsQueryDto
{
    public required int Id { get; init; }
    public required string Number { get; init; }
    public required string SupplierName { get; init; }
    public string? SupplierDocumentNumber { get; init; }
    public required DateTime ReceivedAtUtc { get; init; }
    public required GoodsReceiptStatus Status { get; init; }
    public required int ItemCount { get; init; }
    public required decimal TotalAmount { get; init; }
    public string? CreatedByName { get; init; }
    public DateTime? PostedAtUtc { get; init; }
}
