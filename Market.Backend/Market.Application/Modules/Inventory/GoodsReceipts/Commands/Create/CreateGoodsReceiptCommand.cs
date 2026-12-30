namespace Market.Application.Modules.Inventory.GoodsReceipts.Commands.Create;

public sealed class CreateGoodsReceiptCommand : IRequest<int>
{
    public required string SupplierName { get; set; }

    public string? SupplierDocumentNumber { get; set; }

    public required DateTime ReceivedAtUtc { get; set; }

    public string? Note { get; set; }

    public required List<CreateGoodsReceiptCommandItem> Items { get; set; }
}

public sealed class CreateGoodsReceiptCommandItem
{
    public required int StockItemId { get; set; }

    public required decimal Quantity { get; set; }

    public required decimal UnitPrice { get; set; }
}
