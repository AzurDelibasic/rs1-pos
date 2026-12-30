namespace Market.Application.Modules.Inventory.GoodsReceipts.Commands.Update;

public sealed class UpdateGoodsReceiptCommand : IRequest<Unit>
{
    [JsonIgnore]
    public int Id { get; set; }

    public required string SupplierName { get; set; }

    public string? SupplierDocumentNumber { get; set; }

    public required DateTime ReceivedAtUtc { get; set; }

    public string? Note { get; set; }

    public required List<UpdateGoodsReceiptCommandItem> Items { get; set; }
}

public sealed class UpdateGoodsReceiptCommandItem
{
    public required int StockItemId { get; set; }

    public required decimal Quantity { get; set; }

    public required decimal UnitPrice { get; set; }
}
