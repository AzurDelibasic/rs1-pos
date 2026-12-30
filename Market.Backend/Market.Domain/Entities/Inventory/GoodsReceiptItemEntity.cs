using Market.Domain.Common;

namespace Market.Domain.Entities.Inventory;

public class GoodsReceiptItemEntity : BaseEntity
{
    public int GoodsReceiptId { get; set; }

    public GoodsReceiptEntity? GoodsReceipt { get; set; }

    public int StockItemId { get; set; }

    public StockItemEntity? StockItem { get; set; }

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal LineTotal { get; set; }

    public static class Constraints
    {
        public const decimal QuantityMin = 0.001m;
        public const decimal QuantityMax = 100_000m;
        public const decimal UnitPriceMax = 100_000m;
    }
}
